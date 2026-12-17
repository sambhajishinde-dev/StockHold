using Microsoft.EntityFrameworkCore;
using StockHold.Infrastructure.Persistence;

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