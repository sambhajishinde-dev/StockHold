using StockHold.Application.Abstractions;

namespace StockHold.Application.Inventory.Queries.GetStockAvailability;

public sealed class GetStockAvailabilityHandler
{
    private readonly IInventoryRepository _repository;
    private readonly ITenantContext _tenantContext;

    public GetStockAvailabilityHandler(
        IInventoryRepository repository,
        ITenantContext tenantContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
    }

    public Task<StockAvailabilityResponse?> HandleAsync(
        GetStockAvailabilityQuery query,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetAvailabilityAsync(
            _tenantContext.TenantId,
            query.WarehouseId,
            query.ProductId,
            cancellationToken);
    }
}