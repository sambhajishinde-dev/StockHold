using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using StockHold.Api.ExceptionHandlers;
using StockHold.Domain.Exceptions;
using Xunit;

namespace StockHold.IntegrationTests.ExceptionHandling;

public sealed class GlobalExceptionHandlerTests
{
    [Theory]
    [InlineData("unexpected", 500, "INTERNAL_SERVER_ERROR")]
    [InlineData("domain", 422, "BUSINESS_RULE_VIOLATION")]
    [InlineData("concurrency", 409, "CONCURRENCY_CONFLICT")]
    public async Task TryHandleAsync_ShouldReturnCorrectResponse(
        string exceptionType,
        int expectedStatus,
        string expectedCode)
    {
        // Arrange
        var handler = new GlobalExceptionHandler(
            NullLogger<GlobalExceptionHandler>.Instance);

        var context = new DefaultHttpContext();

        using var responseBody = new MemoryStream();

        context.Response.Body = responseBody;
        context.Request.Path = "/api/v1/test";

        Exception exception = exceptionType switch
        {
            "domain" => new DomainException("Internal test message"),

            "concurrency" => new DbUpdateConcurrencyException(
                "Internal test message"),

            _ => new InvalidOperationException(
                "Internal test message")
        };

        // Act
        var handled = await handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        Assert.True(handled);

        Assert.Equal(
            expectedStatus,
            context.Response.StatusCode);

        responseBody.Position = 0;

        using var document =
            await JsonDocument.ParseAsync(responseBody);

        var json = document.RootElement;

        Assert.Equal(
            expectedCode,
            json.GetProperty("code").GetString());

        Assert.Equal(
            expectedStatus,
            json.GetProperty("status").GetInt32());

        Assert.True(
            json.TryGetProperty("traceId", out _));

        Assert.DoesNotContain(
            "Internal test message",
            json.GetRawText());
    }
}