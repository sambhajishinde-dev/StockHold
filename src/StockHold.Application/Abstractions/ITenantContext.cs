namespace StockHold.Application.Abstractions;

public interface ITenantContext
{
    long TenantId { get; }
}