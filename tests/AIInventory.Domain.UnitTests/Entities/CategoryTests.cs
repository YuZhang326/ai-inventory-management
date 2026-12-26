
using AIInventory.Domain.Entities;
using Xunit;

namespace AIInventory.Domain.UnitTests.Entities;

public sealed class CategoryTests
{
    [Fact]
    public void Constructor_WithValidName_ShouldCreateCategory()
    {
        // Arrange & Act
        var category = new Category("Electronics");

        // Assert
        Assert.NotEqual(Guid.Empty, category.Id);
        Assert.Equal("Electronics", category.Name);
        Assert.True(category.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void Constructor_WithInvalidName_ShouldThrow(
        string name)
    {
        Assert.Throws<ArgumentException>(
            () => new Category(name));
    }

    [Fact]
    public void Update_ShouldChangeDetails()
    {
        var category = new Category("Electronics");

        category.Update("Furniture", "Office furniture");

        Assert.Equal("Furniture", category.Name);
        Assert.Equal("Office furniture", category.Description);
        Assert.NotNull(category.UpdatedAt);
    }

    [Fact]
    public void Deactivate_ShouldDisableCategory()
    {
        var category = new Category("Electronics");

        category.Deactivate();

        Assert.False(category.IsActive);
    }

    [Fact]
    public void Activate_ShouldEnableCategory()
    {
        var category = new Category("Electronics");
        category.Deactivate();

        category.Activate();

        Assert.True(category.IsActive);
    }
}
