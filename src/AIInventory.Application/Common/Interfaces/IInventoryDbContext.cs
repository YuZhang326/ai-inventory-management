using AIInventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIInventory.Application.Common.Interfaces;

public interface IInventoryDbContext
{
    DbSet<Product> Products { get; }

    DbSet<Category> Categories { get; }

    DbSet<Warehouse> Warehouses { get; }

    DbSet<Stock> Stocks { get; }

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}