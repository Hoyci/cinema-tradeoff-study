using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Persistence;

public static class InventoryDbContextOptionsExtensions
{
    /// <summary>Configura o Npgsql mantendo o histórico de migrations no schema do Inventory.</summary>
    public static DbContextOptionsBuilder UseInventoryDatabase(this DbContextOptionsBuilder options, string connectionString) =>
        options.UseNpgsql(
            connectionString,
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", InventoryDbContext.Schema));
}
