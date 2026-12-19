namespace StockHold.Application.Inventory.Queries.GetStockAvailability;

public sealed record StockAvailabilityResponse(
    long WarehouseId,
    long ProductId,
    string SKU,
    int OnHand,
    int Held,
    int Allocated,
    int Available
);