
using AIInventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIInventory.Infrastructure.Persistence.Configurations;

public sealed class StockMovementConfiguration
    : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("stock_movements", table =>
        {
            table.HasCheckConstraint(
                "ck_stock_movements_quantity",
                "\"Quantity\" > 0");

            table.HasCheckConstraint(
                "ck_stock_movements_quantity_before",
                "\"QuantityBefore\" >= 0");

            table.HasCheckConstraint(
                "ck_stock_movements_quantity_after",
                "\"QuantityAfter\" >= 0");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.MovementType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Quantity)
            .HasPrecision(18, 4);

        builder.Property(x => x.QuantityBefore)
            .HasPrecision(18, 4);

        builder.Property(x => x.QuantityAfter)
            .HasPrecision(18, 4);

        builder.Property(x => x.ReferenceNumber)
            .HasMaxLength(100);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.OccurredAt)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.StockId,
            x.OccurredAt
        });

        builder.HasIndex(x => x.OccurredAt);

        builder.HasIndex(x => x.ReferenceNumber);
    }
}
