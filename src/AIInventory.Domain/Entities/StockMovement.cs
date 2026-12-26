
using AIInventory.Domain.Common;
using AIInventory.Domain.Enums;

namespace AIInventory.Domain.Entities;

public sealed class StockMovement : Entity
{
    public Guid StockId { get; private set; }

    public StockMovementType MovementType { get; private set; }

    public decimal Quantity { get; private set; }

    public decimal QuantityBefore { get; private set; }

    public decimal QuantityAfter { get; private set; }

    public string? ReferenceNumber { get; private set; }

    public string? Notes { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    private StockMovement() { }

    internal StockMovement(
        Guid stockId,
        StockMovementType movementType,
        decimal quantity,
        decimal quantityBefore,
        decimal quantityAfter,
        string? referenceNumber,
        string? notes)
    {
        StockId = stockId;
        MovementType = movementType;
        Quantity = quantity;
        QuantityBefore = quantityBefore;
        QuantityAfter = quantityAfter;
        ReferenceNumber = referenceNumber;
        Notes = notes;
        OccurredAt = DateTimeOffset.UtcNow;
    }
}
