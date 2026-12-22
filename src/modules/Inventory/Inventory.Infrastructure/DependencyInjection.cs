using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Inventory.Infrastructure.Persistence;
using Inventory.Application.Seats.Interfaces;
using Inventory.Application.Seats.Services;
using Inventory.Infrastructure.Seats.Repositories;

namespace Inventory.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInventoryModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Inventory");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Connection string 'Inventory' not found.");

        services.AddDbContext<InventoryDbContext>(options => options.UseInventoryDatabase(connectionString));

        services.AddScoped<ISeatService, SeatService>();
        services.AddScoped<ISeatRepository, SeatRepository>();

        return services;
    }
}
