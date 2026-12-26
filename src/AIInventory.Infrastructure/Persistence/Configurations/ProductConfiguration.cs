
using AIInventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIInventory.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration
    : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products", table =>
        {
            table.HasCheckConstraint(
                "ck_products_cost_price",
                "\"CostPrice\" >= 0");

            table.HasCheckConstraint(
                "ck_products_selling_price",
                "\"SellingPrice\" >= 0");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.SKU)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.UnitOfMeasure)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.CostPrice)
            .HasPrecision(18, 4);

        builder.Property(x => x.SellingPrice)
            .HasPrecision(18, 4);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.HasIndex(x => x.SKU)
            .IsUnique();

        builder.HasIndex(x => x.Name);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
