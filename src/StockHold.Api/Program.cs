using Microsoft.EntityFrameworkCore;
using StockHold.Infrastructure.Persistence;

using StockHold.Application.Abstractions;
using StockHold.Application.Inventory.Queries.GetStockAvailability;
using StockHold.Infrastructure.Persistence.Repositories;
using StockHold.Api.Services;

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


var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();  

app.UseAuthorization();

app.MapControllers();

app.Run();