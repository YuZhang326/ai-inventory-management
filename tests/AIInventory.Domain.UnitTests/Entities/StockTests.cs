
using AIInventory.Domain.Entities;
using AIInventory.Domain.Enums;
using Xunit;

namespace AIInventory.Domain.UnitTests.Entities;

public sealed class StockTests
{
    [Fact]
    public void Receive_ShouldIncreaseQuantity()
    {
        var stock = CreateStock();

        stock.Receive(100m);

        Assert.Equal(100m, stock.QuantityOnHand);
        Assert.Equal(100m, stock.AvailableQuantity);
    }

    [Fact]
    public void Receive_ShouldCreateMovement()
    {
        var stock = CreateStock();

        stock.Receive(100m, "PO-001");

        var movement = Assert.Single(stock.Movements);

        Assert.Equal(StockMovementType.Inbound,
            movement.MovementType);

        Assert.Equal(stock.Id, movement.StockId);
        Assert.Equal(100m, movement.Quantity);
        Assert.Equal(0m, movement.QuantityBefore);
        Assert.Equal(100m, movement.QuantityAfter);
        Assert.Equal("PO-001", movement.ReferenceNumber);
    }

    [Fact]
    public void Issue_ShouldDecreaseQuantity()
    {
        var stock = CreateStock();
        stock.Receive(100m);

        stock.Issue(30m);

        Assert.Equal(70m, stock.QuantityOnHand);
        Assert.Equal(2, stock.Movements.Count);
    }

    [Fact]
    public void Issue_WithInsufficientStock_ShouldThrow()
    {
        var stock = CreateStock();
        stock.Receive(100m);

        Assert.Throws<InvalidOperationException>(
            () => stock.Issue(120m));

        Assert.Equal(100m, stock.QuantityOnHand);
        Assert.Single(stock.Movements);
    }

    [Fact]
    public void Reserve_ShouldReduceAvailableQuantity()
    {
        var stock = CreateStock();
        stock.Receive(100m);

        stock.Reserve(30m);

        Assert.Equal(100m, stock.QuantityOnHand);
        Assert.Equal(30m, stock.ReservedQuantity);
        Assert.Equal(70m, stock.AvailableQuantity);
    }

    [Fact]
    public void Reserve_WithInsufficientStock_ShouldThrow()
    {
        var stock = CreateStock();
        stock.Receive(100m);

        Assert.Throws<InvalidOperationException>(
            () => stock.Reserve(120m));

        Assert.Equal(0m, stock.ReservedQuantity);
    }

    [Fact]
    public void ReleaseReservation_ShouldReduceReservedQuantity()
    {
        var stock = CreateStock();
        stock.Receive(100m);
        stock.Reserve(30m);

        stock.ReleaseReservation(10m);

        Assert.Equal(20m, stock.ReservedQuantity);
        Assert.Equal(80m, stock.AvailableQuantity);
    }

    [Fact]
    public void IssueReserved_ShouldReduceBothQuantities()
    {
        var stock = CreateStock();
        stock.Receive(100m);
        stock.Reserve(30m);

        stock.IssueReserved(20m);

        Assert.Equal(80m, stock.QuantityOnHand);
        Assert.Equal(10m, stock.ReservedQuantity);
        Assert.Equal(70m, stock.AvailableQuantity);
    }

    [Fact]
    public void Issue_ShouldNotConsumeReservedStock()
    {
        var stock = CreateStock();
        stock.Receive(100m);
        stock.Reserve(80m);

        Assert.Throws<InvalidOperationException>(
            () => stock.Issue(30m));

        Assert.Equal(100m, stock.QuantityOnHand);
        Assert.Equal(80m, stock.ReservedQuantity);
    }

    [Fact]
    public void Adjust_ShouldCreateAdjustmentMovement()
    {
        var stock = CreateStock();
        stock.Receive(100m);

        stock.Adjust(95m);

        Assert.Equal(95m, stock.QuantityOnHand);

        var movement = stock.Movements.Last();

        Assert.Equal(
            StockMovementType.AdjustmentDecrease,
            movement.MovementType);

        Assert.Equal(5m, movement.Quantity);
        Assert.Equal(100m, movement.QuantityBefore);
        Assert.Equal(95m, movement.QuantityAfter);
    }

    [Fact]
    public void Adjust_BelowReservedQuantity_ShouldThrow()
    {
        var stock = CreateStock();
        stock.Receive(100m);
        stock.Reserve(30m);

        Assert.Throws<InvalidOperationException>(
            () => stock.Adjust(20m));
    }

    [Fact]
    public void NeedsReorder_WhenBelowThreshold_ShouldBeTrue()
    {
        var stock = CreateStock();

        stock.Receive(10m);
        stock.SetReorderLevel(20m);

        Assert.True(stock.NeedsReorder);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Receive_WithInvalidQuantity_ShouldThrow(
        int quantity)
    {
        var stock = CreateStock();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => stock.Receive(quantity));
    }

    private static Stock CreateStock()
    {
        return new Stock(
            Guid.NewGuid(),
            Guid.NewGuid());
    }
}
