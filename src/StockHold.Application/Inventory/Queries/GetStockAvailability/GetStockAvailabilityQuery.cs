namespace StockHold.Application.Inventory.Queries.GetStockAvailability;

public sealed record GetStockAvailabilityQuery(
    long WarehouseId,
    long ProductId
);