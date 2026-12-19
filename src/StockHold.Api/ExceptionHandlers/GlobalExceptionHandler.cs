using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockHold.Domain.Exceptions;

namespace StockHold.Api.ExceptionHandlers;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.Id
            ?? httpContext.TraceIdentifier;

        var (statusCode, title, detail, errorCode) =
            exception switch
            {
                DomainException => (
                    StatusCodes.Status422UnprocessableEntity,
                    "Business rule violation",
                    "The operation violates a business rule.",
                    "BUSINESS_RULE_VIOLATION"
                ),

                DbUpdateConcurrencyException => (
                    StatusCodes.Status409Conflict,
                    "Concurrency conflict",
                    "The resource was modified by another request.",
                    "CONCURRENCY_CONFLICT"
                ),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Internal server error",
                    "An unexpected error occurred.",
                    "INTERNAL_SERVER_ERROR"
                )
            };

        if (statusCode >= 500)
        {
            _logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}",
                traceId);
        }
        else
        {
            _logger.LogWarning(
                "Handled exception: {ErrorCode}. TraceId: {TraceId}",
                errorCode,
                traceId);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path.Value
        };

        problemDetails.Extensions["traceId"] = traceId;
        problemDetails.Extensions["code"] = errorCode;

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}