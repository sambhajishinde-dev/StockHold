using StockHold.Domain.Exceptions;
using StockHold.Domain.Reservations;
using Xunit;

namespace StockHold.UnitTests.Reservations;

public class ReservationTests
{
    private readonly DateTime _now = new(
        2026, 12, 16, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_ShouldSetExpiryTo15Minutes()
    {
        var reservation = new Reservation(
            1, 1, 1, 5, _now);

        Assert.Equal(
            ReservationStatus.Active,
            reservation.Status);

        Assert.Equal(
            _now.AddMinutes(15),
            reservation.ExpiresAtUtc);
    }

    [Fact]
    public void Confirm_BeforeExpiry_ShouldSucceed()
    {
        var reservation = new Reservation(
            1, 1, 1, 5, _now);

        reservation.Confirm(_now.AddMinutes(10));

        Assert.Equal(
            ReservationStatus.Confirmed,
            reservation.Status);
    }

    [Fact]
    public void Confirm_AtExpiry_ShouldThrowException()
    {
        var reservation = new Reservation(
            1, 1, 1, 5, _now);

        Assert.Throws<DomainException>(() =>
            reservation.Confirm(_now.AddMinutes(15)));
    }

    [Fact]
    public void Expire_After15Minutes_ShouldSucceed()
    {
        var reservation = new Reservation(
            1, 1, 1, 5, _now);

        reservation.Expire(_now.AddMinutes(15));

        Assert.Equal(
            ReservationStatus.Expired,
            reservation.Status);
    }

    [Fact]
    public void Cancel_ShouldChangeStatus()
    {
        var reservation = new Reservation(
            1, 1, 1, 5, _now);

        reservation.Cancel(_now.AddMinutes(5));

        Assert.Equal(
            ReservationStatus.Cancelled,
            reservation.Status);
    }
}