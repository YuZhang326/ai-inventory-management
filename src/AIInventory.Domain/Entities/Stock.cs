
using AIInventory.Domain.Common;
using AIInventory.Domain.Enums;

namespace AIInventory.Domain.Entities;

public sealed class Stock : AuditableEntity
{
    private readonly List<StockMovement> _movements = new();

    public Guid ProductId { get; private set; }

    public Guid WarehouseId { get; private set; }

    public decimal QuantityOnHand { get; private set; }

    public decimal ReservedQuantity { get; private set; }

    public decimal AvailableQuantity =>
        QuantityOnHand - ReservedQuantity;

    public decimal ReorderLevel { get; private set; }

    public bool NeedsReorder =>
        AvailableQuantity <= ReorderLevel;

    public IReadOnlyCollection<StockMovement> Movements =>
        _movements.AsReadOnly();

    private Stock() { }

    public Stock(Guid productId, Guid warehouseId)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException(
                "Product is required.", nameof(productId));

        if (warehouseId == Guid.Empty)
            throw new ArgumentException(
                "Warehouse is required.", nameof(warehouseId));

        ProductId = productId;
        WarehouseId = warehouseId;
    }

    public void Receive(
        decimal quantity,
        string? referenceNumber = null,
        string? notes = null)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(quantity);

        ApplyMovement(
            StockMovementType.Inbound,
            quantity,
            quantity,
            referenceNumber,
            notes);
    }

    public void Issue(
        decimal quantity,
        string? referenceNumber = null,
        string? notes = null)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(quantity);

        if (quantity > AvailableQuantity)
            throw new InvalidOperationException(
                "Insufficient available stock.");

        ApplyMovement(
            StockMovementType.Outbound,
            quantity,
            -quantity,
            referenceNumber,
            notes);
    }

    public void Reserve(decimal quantity)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(quantity);

        if (quantity > AvailableQuantity)
            throw new InvalidOperationException(
                "Insufficient stock to reserve.");

        ReservedQuantity += quantity;

        MarkAsUpdated();
    }

    public void ReleaseReservation(decimal quantity)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(quantity);

        if (quantity > ReservedQuantity)
            throw new InvalidOperationException(
                "Quantity exceeds reserved stock.");

        ReservedQuantity -= quantity;

        MarkAsUpdated();
    }

    public void IssueReserved(
        decimal quantity,
        string? referenceNumber = null)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegativeOrZero(quantity);

        if (quantity > ReservedQuantity)
            throw new InvalidOperationException(
                "Insufficient reserved stock.");

        ReservedQuantity -= quantity;

        ApplyMovement(
            StockMovementType.Outbound,
            quantity,
            -quantity,
            referenceNumber,
            "Reserved stock issued.");
    }

    public void Adjust(
        decimal actualQuantity,
        string? notes = null)
    {
        ArgumentOutOfRangeException
            .ThrowIfNegative(actualQuantity);

        if (actualQuantity < ReservedQuantity)
            throw new InvalidOperationException(
                "Actual quantity cannot be below reserved stock.");

        var difference = actualQuantity - QuantityOnHand;

        if (difference == 0)
            return;

        var movementType = difference > 0
            ? StockMovementType.AdjustmentIncrease
            : StockMovementType.AdjustmentDecrease;

        ApplyMovement(
            movementType,
            Math.Abs(difference),
            difference,
            null,
            notes);
    }

    public void SetReorderLevel(decimal quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(quantity);

        ReorderLevel = quantity;

        MarkAsUpdated();
    }

    private void ApplyMovement(
        StockMovementType movementType,
        decimal quantity,
        decimal change,
        string? referenceNumber,
        string? notes)
    {
        var before = QuantityOnHand;

        QuantityOnHand += change;

        _movements.Add(new StockMovement(
            Id,
            movementType,
            quantity,
            before,
            QuantityOnHand,
            referenceNumber,
            notes));

        MarkAsUpdated();
    }
}
