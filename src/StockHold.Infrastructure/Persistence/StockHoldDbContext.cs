using Microsoft.EntityFrameworkCore;
using StockHold.Domain.Tenants;
using StockHold.Domain.Products;
using StockHold.Domain.Warehouses;
using StockHold.Domain.Inventory;
using StockHold.Domain.Reservations;

namespace StockHold.Infrastructure.Persistence;

public sealed class StockHoldDbContext : DbContext
{
    public StockHoldDbContext(
        DbContextOptions<StockHoldDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Warehouse> Warehouses => Set<Warehouse>();

    public DbSet<StockBalance> StockBalances => Set<StockBalance>();

    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(StockHoldDbContext).Assembly);
    }
}