using StockHold.Application.Abstractions;
using StockHold.Application.Inventory.Queries.GetStockAvailability;
using Xunit;

namespace StockHold.UnitTests.Inventory;

public sealed class GetStockAvailabilityHandlerTests
{
    [Fact]
    public async Task HandleAsync_ShouldUseCurrentTenant()
    {
        var repository = new FakeInventoryRepository();

        var handler = new GetStockAvailabilityHandler(
            repository,
            new FakeTenantContext());

        var query = new GetStockAvailabilityQuery(1, 1);

        var result = await handler.HandleAsync(query);

        Assert.NotNull(result);
        Assert.Equal(10, result.Available);
        Assert.Equal(2L, repository.ReceivedTenantId);
    }

    private sealed class FakeTenantContext : ITenantContext
    {
        public long TenantId => 2;
    }

    private sealed class FakeInventoryRepository
        : IInventoryRepository
    {
        public long ReceivedTenantId { get; private set; }

        public Task<StockAvailabilityResponse?> GetAvailabilityAsync(
            long tenantId,
            long warehouseId,
            long productId,
            CancellationToken cancellationToken = default)
        {
            ReceivedTenantId = tenantId;

            StockAvailabilityResponse response = new(
                warehouseId,
                productId,
                "SSD-1TB",
                10,
                0,
                0,
                10);

            return Task.FromResult<StockAvailabilityResponse?>(
                response);
        }
    }
}