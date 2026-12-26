
using AIInventory.Domain.Common;

namespace AIInventory.Domain.Entities;

public sealed class Product : AuditableEntity
{
    public string SKU { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public Guid CategoryId { get; private set; }

    public string UnitOfMeasure { get; private set; } = "EA";

    public decimal CostPrice { get; private set; }

    public decimal SellingPrice { get; private set; }

    public bool IsActive { get; private set; } = true;

    private Product() { }

    public Product(
        string sku,
        string name,
        Guid categoryId,
        string unitOfMeasure = "EA",
        string? description = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sku);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(unitOfMeasure);

        if (categoryId == Guid.Empty)
            throw new ArgumentException(
                "Category is required.", nameof(categoryId));

        SKU = sku.Trim().ToUpperInvariant();
        Name = name.Trim();
        CategoryId = categoryId;
        UnitOfMeasure = unitOfMeasure.Trim().ToUpperInvariant();
        Description = description?.Trim();
    }

    public void UpdateDetails(
        string name,
        string? description,
        string unitOfMeasure)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(unitOfMeasure);

        Name = name.Trim();
        Description = description?.Trim();
        UnitOfMeasure = unitOfMeasure.Trim().ToUpperInvariant();

        MarkAsUpdated();
    }

    public void UpdatePricing(
        decimal costPrice,
        decimal sellingPrice)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(costPrice);
        ArgumentOutOfRangeException.ThrowIfNegative(sellingPrice);

        CostPrice = costPrice;
        SellingPrice = sellingPrice;

        MarkAsUpdated();
    }

    public void ChangeCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
            throw new ArgumentException(
                "Category is required.", nameof(categoryId));

        CategoryId = categoryId;

        MarkAsUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }
}
