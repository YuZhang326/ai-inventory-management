
using AIInventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AIInventory.Application.Common.Interfaces;

namespace AIInventory.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration
            .GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string is missing.");

        services.AddDbContext<InventoryDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });

        services.AddScoped<IInventoryDbContext>(provider =>
            provider.GetRequiredService<InventoryDbContext>());

        services.AddHealthChecks()
            .AddNpgSql(
                connectionString,
                name: "postgresql");

        return services;
    }
}
