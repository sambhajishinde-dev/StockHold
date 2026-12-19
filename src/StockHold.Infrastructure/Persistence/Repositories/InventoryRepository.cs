using Microsoft.EntityFrameworkCore;
using StockHold.Application.Abstractions;
using StockHold.Application.Inventory.Queries.GetStockAvailability;

namespace StockHold.Infrastructure.Persistence.Repositories;

public sealed class InventoryRepository : IInventoryRepository
{
    private readonly StockHoldDbContext _dbContext;

    public InventoryRepository(
        StockHoldDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<StockAvailabilityResponse?> GetAvailabilityAsync(
        long tenantId,
        long warehouseId,
        long productId,
        CancellationToken cancellationToken = default)
    {
        var query =
            from stock in _dbContext.StockBalances.AsNoTracking()

            join product in _dbContext.Products.AsNoTracking()
                on new
                {
                    stock.TenantId,
                    Id = stock.ProductId
                }
                equals new
                {
                    product.TenantId,
                    product.Id
                }

            join warehouse in _dbContext.Warehouses.AsNoTracking()
                on new
                {
                    stock.TenantId,
                    Id = stock.WarehouseId
                }
                equals new
                {
                    warehouse.TenantId,
                    warehouse.Id
                }

            join tenant in _dbContext.Tenants.AsNoTracking()
                on stock.TenantId equals tenant.Id

            where stock.TenantId == tenantId
                && stock.WarehouseId == warehouseId
                && stock.ProductId == productId
                && product.IsActive
                && warehouse.IsActive
                && tenant.IsActive

            select new StockAvailabilityResponse(
                stock.WarehouseId,
                stock.ProductId,
                product.SKU,
                stock.OnHand,
                stock.Held,
                stock.Allocated,
                stock.OnHand - stock.Held - stock.Allocated
            );

        return query.SingleOrDefaultAsync(cancellationToken);
    }
}