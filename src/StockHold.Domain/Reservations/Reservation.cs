using StockHold.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockHold.Domain.Reservations;

public sealed class Reservation
{

    public Guid Id
    {
        get; private set;
    }
    public long TenantId
    {
        get; private set;
    }
    public long StockBalancedId { get; private set; }

    public long CustomerId { get; private set; }
    public int Quantity { get; private set; }

    public ReservationStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime? ConfirmedAtUtc { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }
    public DateTime? ExpiredAtUtc { get; private set; }

    public long StockBalanceId { get; private set; }

    private Reservation()
    {
    }

    public Reservation(long tenantId, long StockBalancedId, long customerId, int quantity,DateTime utcNow)
    {
        if (tenantId <= 0)
        {
            throw new DomainException("Invalid tenant.");
        }
        if (StockBalancedId <= 0)
        {
            throw new DomainException("Invalid stock balanced.");
        }
        if (customerId <= 0)
        {
            throw new DomainException("Invalid customer.");
        }
        if (quantity <= 0)
        {
            throw new DomainException("Quantity must be greater than zero.");
        }
        Id = Guid.NewGuid();

        TenantId = tenantId;
        StockBalancedId = StockBalancedId;
        CustomerId = customerId;
        Quantity = quantity;

        Status = ReservationStatus.Active;
        CreatedAtUtc = utcNow;
        ExpiresAtUtc = utcNow.AddMinutes(15);
    }
    public bool IsExpired(DateTime utcNow)
    {
        return utcNow >= ExpiresAtUtc;
    }

    public void Confirm(DateTime utcNow)
    {
        EnsureActive();

        if(IsExpired(utcNow))
            throw new DomainException("Reservation has expired.");

        Status = ReservationStatus.Confirmed;
        ConfirmedAtUtc = utcNow;
    }

    public void Cancel(DateTime utcNow)
    {
        EnsureActive();

        Status = ReservationStatus.Cancelled;
        CancelledAtUtc = utcNow;
    }

    public void Expire(DateTime utcNow)
    {
        EnsureActive();

        if (!IsExpired(utcNow))
            throw new DomainException("Reservation expiry time has not been reached");

        Status = ReservationStatus.Expired;
        ExpiredAtUtc = utcNow;

    }

    private void EnsureActive()
    {
        if(Status != ReservationStatus.Active)
            throw new DomainException( $"Reservation is alredy {Status}.");

    }

}
