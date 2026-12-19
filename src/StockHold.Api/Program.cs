using Microsoft.EntityFrameworkCore;
using StockHold.Api.ExceptionHandlers;
using StockHold.Api.Services;
using StockHold.Application.Abstractions;
using StockHold.Application.Inventory.Queries.GetStockAvailability;
using StockHold.Domain.Exceptions;
using StockHold.Infrastructure.Persistence;
using StockHold.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Register application services.

builder.Services.AddControllers();

builder.Services.AddOpenApi();












// Configure SQL Server and EF Core.

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "DefaultConnection is not configured.");

builder.Services.AddDbContext<StockHoldDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();

builder.Services.AddScoped<GetStockAvailabilityHandler>();

if (!builder.Environment.IsDevelopment())
{
    throw new InvalidOperationException(
        "Authenticated tenant resolution must be configured.");
}

var tenantId = builder.Configuration
    .GetValue<long>("DevelopmentTenantId");

if (tenantId <= 0)
{
    throw new InvalidOperationException(
        "DevelopmentTenantId is not configured.");
}

builder.Services.AddSingleton<ITenantContext>(
    new DevelopmentTenantContext(tenantId));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();




////testing

//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();

//    app.MapGet(
//        "/api/v1/debug/unexpected",
//        IResult () => throw new InvalidOperationException(
//            "Testing unexpected exception"));

//    app.MapGet(
//        "/api/v1/debug/business-rule",
//        IResult () => throw new DomainException(
//            "Insufficient available stock"));

//    app.MapGet(
//        "/api/v1/debug/concurrency",
//        IResult () => throw new DbUpdateConcurrencyException(
//            "Testing concurrency conflict"));
//}
////testing











// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();  

app.UseAuthorization();

app.MapControllers();

app.Run();