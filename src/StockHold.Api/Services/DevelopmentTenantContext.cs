using StockHold.Application.Abstractions;

namespace StockHold.Api.Services;

public sealed class DevelopmentTenantContext : ITenantContext
{
    public long TenantId { get; }

    public DevelopmentTenantContext(long tenantId)
    {
        TenantId = tenantId;
    }
}