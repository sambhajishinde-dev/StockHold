using StockHold.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockHold.Domain.Warehouses;

public sealed class Warehouse
{
    public long Id { get; private set; }

    public long TenantId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string code { get; private set; } = string.Empty;

    public String Location { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private Warehouse()
    {

    }

    public Warehouse(long tenantId, string name, string code, string location)
    {
        if (tenantId <= 0)
        {
            throw new DomainException("Invalid tenant.");
        }
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Warehouse name is required.");
        }
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Warehouse code is required.");
        }
        if (string.IsNullOrWhiteSpace(location))
        {
            throw new DomainException("Warehouse location is required.");
        }

        TenantId = tenantId;
        Name = name.Trim();
        code = code.Trim().ToUpperInvariant();
        Location = location.Trim();
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Update(string name, string location)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Warehouse name is required.");
        }
       
        if (string.IsNullOrWhiteSpace(location))
        {
            throw new DomainException("Warehouse location is required.");
        }
        Name = name.Trim();
       
        Location = location.Trim();
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

}
