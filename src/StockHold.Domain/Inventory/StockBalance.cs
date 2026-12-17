using StockHold.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockHold.Domain.Inventory;

public sealed class StockBalance
{

    public long Id { get; private set; }
    public long TenantId { get; private set; }
    public long ProductId { get; private set; }
    public long WarehouseId { get; private set; }
    public int OnHand { get; private set; }
    public int Held { get; private set; }
    public int Allocated { get; private set; }
    public int Available => OnHand - Held - Allocated;
    public DateTime UpdatedAtUtc { get; private set; }

    private StockBalance()
    {
    }

    public StockBalance(long tenantId, long productId, long warehouseId, int initialQuantity)
    {
        if (tenantId <= 0)
        {
            throw new DomainException("Invalid tenant.");
        }
        if (productId <= 0)
        {
            throw new DomainException("Invalid product.");
        }
        if (warehouseId <= 0)
        {
            throw new DomainException("Invalid warehouse.");
        }
        
        if (initialQuantity < 0)
        {
            throw new DomainException("initialQuantity quantity cannot be negative.");
        }
        TenantId = tenantId;
        ProductId = productId;
        WarehouseId = warehouseId;

        OnHand = initialQuantity ;
        Held = 0;
        Allocated = 0;

        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Receive(int quantity)
    {
        ValidateQuantity(quantity);

        if(quantity > int.MaxValue - OnHand)
            throw new DomainException("Stock quantity limit exceeded.");



        OnHand += quantity;

        UpdateTimestamp();
        
    }

    public void Reserve(int quantity)
    {
        ValidateQuantity(quantity);

        if(Available < quantity)
            throw new DomainException("Insufficient available stock to reserve.");

        Held += quantity;

        UpdateTimestamp();
    }

    public void Release(int quantity)
    {
        ValidateQuantity(quantity);

        if(Held < quantity)
            throw new DomainException("Insufficient held stock to release.");


        Held -= quantity;

        UpdateTimestamp();


    }

    public void Allocate(int quantity)
    {
        ValidateQuantity(quantity);

        if (Held < quantity)
            throw new DomainException("Insufficient Held Stock");

        Held -= quantity;
        Allocated += quantity;

        UpdateTimestamp();
    }

    public void Dispatch(int quantity)
    {
        ValidateQuantity(quantity);

        if(Allocated < quantity)
            throw new DomainException("Insufficient allocated stock to dispatch.");

        Allocated -= quantity;
        OnHand -= quantity;

        UpdateTimestamp();
    }

    public void ReleaseAllocation(int quantity)
    {
        ValidateQuantity(quantity);

        if (Allocated < quantity)
            throw new DomainException("Insufficient allocated stock to release.");
        
        Allocated -= quantity;
        
       
        UpdateTimestamp();
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");
    }

    private void UpdateTimestamp()
    {
        UpdatedAtUtc = DateTime.UtcNow;
    }





}


