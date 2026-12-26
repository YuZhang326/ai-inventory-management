
using AIInventory.Domain.Entities;
using Xunit;

namespace AIInventory.Domain.UnitTests.Entities;

public sealed class WarehouseTests
{
    [Fact]
    public void Constructor_ShouldNormalizeCode()
    {
        var warehouse = new Warehouse(
            " akl-001 ",
            "Auckland Warehouse");

        Assert.Equal("AKL-001", warehouse.Code);
        Assert.True(warehouse.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithInvalidCode_ShouldThrow(
        string code)
    {
        Assert.Throws<ArgumentException>(() =>
            new Warehouse(code, "Auckland"));
    }

    [Fact]
    public void Update_ShouldChangeDetails()
    {
        var warehouse = new Warehouse(
            "AKL-001", "Auckland");

        warehouse.Update(
            "North Shore Warehouse",
            "Auckland, New Zealand");

        Assert.Equal("North Shore Warehouse", warehouse.Name);
        Assert.Equal("Auckland, New Zealand", warehouse.Address);
        Assert.NotNull(warehouse.UpdatedAt);
    }

    [Fact]
    public void Deactivate_ShouldDisableWarehouse()
    {
        var warehouse = new Warehouse("AKL-001", "Auckland");

        warehouse.Deactivate();

        Assert.False(warehouse.IsActive);
    }
}
