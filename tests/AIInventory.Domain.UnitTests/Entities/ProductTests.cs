
using AIInventory.Domain.Entities;
using Xunit;

namespace AIInventory.Domain.UnitTests.Entities;

public sealed class ProductTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateProduct()
    {
        var categoryId = Guid.NewGuid();

        var product = new Product(
            "sku-001",
            "MacBook Pro",
            categoryId);

        Assert.Equal("SKU-001", product.SKU);
        Assert.Equal("MacBook Pro", product.Name);
        Assert.Equal(categoryId, product.CategoryId);
        Assert.Equal("EA", product.UnitOfMeasure);
        Assert.True(product.IsActive);
    }

    [Fact]
    public void Constructor_WithEmptyCategoryId_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            new Product("SKU-001", "MacBook", Guid.Empty));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithInvalidSku_ShouldThrow(
        string sku)
    {
        Assert.Throws<ArgumentException>(() =>
            new Product(sku, "MacBook", Guid.NewGuid()));
    }

    [Fact]
    public void UpdatePricing_WithValidPrices_ShouldSucceed()
    {
        var product = CreateProduct();

        product.UpdatePricing(1000m, 1500m);

        Assert.Equal(1000m, product.CostPrice);
        Assert.Equal(1500m, product.SellingPrice);
    }

    [Theory]
    [InlineData(-1, 100)]
    [InlineData(100, -1)]
    public void UpdatePricing_WithNegativePrice_ShouldThrow(
        int costPrice,
        int sellingPrice)
    {
        var product = CreateProduct();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            product.UpdatePricing(costPrice, sellingPrice));
    }

    [Fact]
    public void ChangeCategory_ShouldUpdateCategoryId()
    {
        var product = CreateProduct();
        var categoryId = Guid.NewGuid();

        product.ChangeCategory(categoryId);

        Assert.Equal(categoryId, product.CategoryId);
    }

    [Fact]
    public void Deactivate_ShouldDisableProduct()
    {
        var product = CreateProduct();

        product.Deactivate();

        Assert.False(product.IsActive);
    }

    private static Product CreateProduct()
    {
        return new Product(
            "SKU-001",
            "MacBook Pro",
            Guid.NewGuid());
    }
}
