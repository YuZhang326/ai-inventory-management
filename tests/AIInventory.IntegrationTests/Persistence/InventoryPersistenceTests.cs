
using AIInventory.Domain.Entities;
using AIInventory.IntegrationTests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;
using AIInventory.Domain.Enums;

namespace AIInventory.IntegrationTests.Persistence;

public sealed class InventoryPersistenceTests
    : IClassFixture<PostgreSqlFixture>
{
    private readonly PostgreSqlFixture _fixture;

    public InventoryPersistenceTests(PostgreSqlFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Migration_ShouldCreateDatabase()
    {
        await using var context = _fixture.CreateDbContext();

        Assert.True(await context.Database.CanConnectAsync());

        var applied =
            await context.Database.GetAppliedMigrationsAsync();

        Assert.NotEmpty(applied);

        var pending =
            await context.Database.GetPendingMigrationsAsync();

        Assert.Empty(pending);
    }

    [Fact]
    public async Task Category_ShouldPersistSuccessfully()
    {
        await using var context = _fixture.CreateDbContext();

        var category = new Category($"Category-{Guid.NewGuid()}");

        context.Categories.Add(category);

        await context.SaveChangesAsync();

        context.ChangeTracker.Clear();

        var saved = await context.Categories
            .SingleAsync(x => x.Id == category.Id);

        Assert.Equal(category.Name, saved.Name);
        Assert.Equal(category.Id, saved.Id);
    }

    [Fact]
    public async Task Product_DuplicateSku_ShouldFail()
    {
        await using var context = _fixture.CreateDbContext();

        var category = new Category($"Category-{Guid.NewGuid()}");
        var sku = $"SKU-{Guid.NewGuid()}";

        context.Categories.Add(category);

        context.Products.AddRange(
            new Product(sku, "Product A", category.Id),
            new Product(sku, "Product B", category.Id));

        await Assert.ThrowsAsync<DbUpdateException>(
            () => context.SaveChangesAsync());
    }

    [Fact]
    public async Task Product_InvalidCategory_ShouldFail()
    {
        await using var context = _fixture.CreateDbContext();

        var product = new Product(
            $"SKU-{Guid.NewGuid()}",
            "Invalid Product",
            Guid.NewGuid());

        context.Products.Add(product);

        await Assert.ThrowsAsync<DbUpdateException>(
            () => context.SaveChangesAsync());
    }

    [Fact]
    public async Task Stock_DuplicateProductWarehouse_ShouldFail()
    {
        var stockId = await SeedStockAsync();

        await using var context = _fixture.CreateDbContext();

        var existing = await context.Stocks
            .SingleAsync(x => x.Id == stockId);

        context.Stocks.Add(new Stock(
            existing.ProductId,
            existing.WarehouseId));

        await Assert.ThrowsAsync<DbUpdateException>(
            () => context.SaveChangesAsync());
    }

    

[Fact]
public async Task Stock_ShouldPersistWithMovements()
{
    // Arrange
    var stockId = await SeedStockAsync();

    await using var context = _fixture.CreateDbContext();

    var stock = await context.Stocks
        .Include(x => x.Movements)
        .SingleAsync(x => x.Id == stockId);

    // Act
    stock.Issue(30m);

    context.ChangeTracker.DetectChanges();

    var newMovement = stock.Movements
        .Single(x => x.MovementType == StockMovementType.Outbound);

    var movementEntry = context.Entry(newMovement);

    // Verify EF Core change tracking
    Assert.Equal(EntityState.Added, movementEntry.State);

    var debugView = context.ChangeTracker.DebugView.LongView;

    try
    {
        await context.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException ex)
    {
        var details = new System.Text.StringBuilder();

        details.AppendLine("=== CHANGE TRACKER ===");
        details.AppendLine(debugView);

        details.AppendLine("=== CONCURRENCY ERROR ===");

        foreach (var failedEntry in ex.Entries)
        {
            details.AppendLine(
                $"Entity: {failedEntry.Metadata.ClrType.Name}");

            details.AppendLine(
                $"State: {failedEntry.State}");

            foreach (var property in failedEntry.Properties)
            {
                details.AppendLine(
                    $"{property.Metadata.Name}: " +
                    $"Original={property.OriginalValue}, " +
                    $"Current={property.CurrentValue}");
            }
        }

        throw new InvalidOperationException(
            details.ToString(), ex);
    }

    context.ChangeTracker.Clear();

    // Assert
    var saved = await context.Stocks
        .Include(x => x.Movements)
        .SingleAsync(x => x.Id == stockId);

    Assert.Equal(70m, saved.QuantityOnHand);
    Assert.Equal(2, saved.Movements.Count);
}



    [Fact]
    public async Task Stock_ConcurrentUpdate_ShouldThrow()
    {
        var stockId = await SeedStockAsync();

        await using var contextA = _fixture.CreateDbContext();
        await using var contextB = _fixture.CreateDbContext();

        var stockA = await contextA.Stocks
            .SingleAsync(x => x.Id == stockId);

        var stockB = await contextB.Stocks
            .SingleAsync(x => x.Id == stockId);

        stockA.Issue(30m);
        stockB.Issue(50m);

        await contextA.SaveChangesAsync();

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
            () => contextB.SaveChangesAsync());

        await using var verification = _fixture.CreateDbContext();

        var saved = await verification.Stocks
            .Include(x => x.Movements)
            .SingleAsync(x => x.Id == stockId);

        Assert.Equal(70m, saved.QuantityOnHand);
        Assert.Equal(2, saved.Movements.Count);
    }

    private async Task<Guid> SeedStockAsync()
    {
        await using var context = _fixture.CreateDbContext();

        var suffix = Guid.NewGuid().ToString("N");

        var category = new Category($"Category-{suffix}");

        var product = new Product(
            $"SKU-{suffix}",
            "Test Product",
            category.Id);

        var warehouse = new Warehouse(
            $"WH-{suffix}",
            "Test Warehouse");

        var stock = new Stock(product.Id, warehouse.Id);

        stock.Receive(100m);

        context.Categories.Add(category);
        context.Products.Add(product);
        context.Warehouses.Add(warehouse);
        context.Stocks.Add(stock);

        await context.SaveChangesAsync();

        return stock.Id;
    }
}
