using StockHold.Application.Inventory.Queries.GetStockAvailability;

namespace StockHold.Application.Abstractions;

public interface IInventoryRepository
{
    Task<StockAvailabilityResponse?> GetAvailabilityAsync(
        long tenantId,
        long warehouseId,
        long productId,
        CancellationToken cancellationToken = default);
}