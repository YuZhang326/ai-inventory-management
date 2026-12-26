
using AIInventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIInventory.Infrastructure.Persistence.Configurations;

public sealed class StockConfiguration
    : IEntityTypeConfiguration<Stock>
{
    public void Configure(EntityTypeBuilder<Stock> builder)
    {
        builder.ToTable("stocks", table =>
        {
            table.HasCheckConstraint(
                "ck_stocks_quantity_on_hand",
                "\"QuantityOnHand\" >= 0");

            table.HasCheckConstraint(
                "ck_stocks_reserved_quantity",
                "\"ReservedQuantity\" >= 0");

            table.HasCheckConstraint(
                "ck_stocks_reserved_limit",
                "\"ReservedQuantity\" <= \"QuantityOnHand\"");

            table.HasCheckConstraint(
                "ck_stocks_reorder_level",
                "\"ReorderLevel\" >= 0");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.QuantityOnHand)
            .HasPrecision(18, 4);

        builder.Property(x => x.ReservedQuantity)
            .HasPrecision(18, 4);

        builder.Property(x => x.ReorderLevel)
            .HasPrecision(18, 4);

        builder.Ignore(x => x.AvailableQuantity);

        builder.Ignore(x => x.NeedsReorder);

        builder.HasIndex(x => new
        {
            x.ProductId,
            x.WarehouseId
        }).IsUnique();

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Warehouse>()
            .WithMany()
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Movements)
            .WithOne()
            .HasForeignKey(x => x.StockId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(x => x.Movements)
            .HasField("_movements")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Property<uint>("Version")
            .IsRowVersion();
    }
}
