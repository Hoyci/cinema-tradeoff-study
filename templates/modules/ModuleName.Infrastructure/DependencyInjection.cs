using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuleName.Infrastructure.Persistence;

namespace ModuleName.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddModuleNameModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ModuleName");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Connection string 'ModuleName' not found.");

        services.AddDbContext<ModuleNameDbContext>(options => options.UseNpgsql(
            connectionString,
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", ModuleNameDbContext.Schema)));

        return services;
    }
}
