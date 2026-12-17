using StockHold.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockHold.Domain.Products;

public sealed class Product
{

    public long Id { get; private set; }

    public long TenantId { get; private set; }

    public string SKU { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public bool IsActive { get; private set; }
    private Product()
    {
    }

    public Product(long tenantId, string sku, string name, decimal price)
    {
        if(tenantId <= 0)
        {
            throw new DomainException("Invalid tenant.");
        }

        if(string.IsNullOrWhiteSpace(sku))
        {
            throw new DomainException("SKU is required.");
        }

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name is required.");

        if(price < 0)
        {
            throw new DomainException("Price cannot be negative.");
        }






        TenantId = tenantId;
        SKU = sku.Trim().ToUpperInvariant();
        Name = name.Trim();
        Price = price;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateName(string name)
    {
        if(string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name is required.");
        Name = name.Trim();
    }

    public void UpdatePrice(decimal price)
    {
        if (price < 0)
            throw new DomainException("Price cannot be negative.");
        Price = price;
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