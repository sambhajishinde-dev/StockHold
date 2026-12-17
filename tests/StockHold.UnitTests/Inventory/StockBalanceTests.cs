using StockHold.Domain.Exceptions;
using StockHold.Domain.Inventory;
using Xunit;

namespace StockHold.UnitTests.Inventory;

public class StockBalanceTests
{
    [Fact]
    public void Reserve_WithSufficientStock_ShouldIncreaseHeld()
    {
        // Arrange
        var stock = new StockBalance(1, 1, 1, 100);

        // Act
        stock.Reserve(20);

        // Assert
        Assert.Equal(100, stock.OnHand);
        Assert.Equal(20, stock.Held);
        Assert.Equal(80, stock.Available);
    }

    [Fact]
    public void Reserve_WithInsufficientStock_ShouldThrowException()
    {
        var stock = new StockBalance(1, 1, 1, 10);

        Assert.Throws<DomainException>(
            () => stock.Reserve(20));

        Assert.Equal(10, stock.Available);
        Assert.Equal(0, stock.Held);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Reserve_WithInvalidQuantity_ShouldThrowException(
        int quantity)
    {
        var stock = new StockBalance(1, 1, 1, 100);

        Assert.Throws<DomainException>(
            () => stock.Reserve(quantity));
    }

    [Fact]
    public void Release_ShouldRestoreAvailableStock()
    {
        var stock = new StockBalance(1, 1, 1, 100);

        stock.Reserve(20);
        stock.Release(20);

        Assert.Equal(0, stock.Held);
        Assert.Equal(100, stock.Available);
    }

    [Fact]
    public void Allocate_ShouldMoveHeldStockToAllocated()
    {
        var stock = new StockBalance(1, 1, 1, 100);

        stock.Reserve(20);
        stock.Allocate(20);

        Assert.Equal(0, stock.Held);
        Assert.Equal(20, stock.Allocated);
        Assert.Equal(80, stock.Available);
    }

    [Fact]
    public void Dispatch_ShouldReducePhysicalStock()
    {
        var stock = new StockBalance(1, 1, 1, 100);

        stock.Reserve(20);
        stock.Allocate(20);
        stock.Dispatch(20);

        Assert.Equal(80, stock.OnHand);
        Assert.Equal(0, stock.Held);
        Assert.Equal(0, stock.Allocated);
        Assert.Equal(80, stock.Available);
    }
}