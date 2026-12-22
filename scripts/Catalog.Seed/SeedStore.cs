using Catalog.Domain.Movies;
using Catalog.Domain.Rooms;
using Catalog.Domain.Showtimes;
using Catalog.Domain.Theaters;
using Catalog.Infrastructure.Persistence;
using Inventory.Domain.Seats;
using Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Seed;

public sealed class SeedStore(string connectionString)
{
    private const string DeleteSql = """
        DELETE FROM inventory.seat_reservations;
        DELETE FROM inventory.seats;
        DELETE FROM catalog.showtimes;
        DELETE FROM catalog.rooms;
        DELETE FROM catalog.theaters;
        DELETE FROM catalog.movies;
        """;

    public async Task EnsureSchemaAsync(CancellationToken cancellationToken)
    {
        await using var db = CreateDbContext();
        await db.Database.MigrateAsync(cancellationToken);

        await using var inventoryDb = CreateInventoryDbContext();
        await inventoryDb.Database.MigrateAsync(cancellationToken);
    }

    public async Task ResetAsync(bool force, CancellationToken cancellationToken)
    {
        await using var db = CreateDbContext();

        if (await db.Movies.AsNoTracking().AnyAsync(cancellationToken) && !force)
            throw new InvalidOperationException("O banco já contém filmes. Use --force para substituir os dados.");

        if (force)
            await db.Database.ExecuteSqlRawAsync(DeleteSql, cancellationToken);
    }

    public async Task SaveAsync(
        Theater theater,
        IReadOnlyList<Movie> movies,
        IReadOnlyList<Room> rooms,
        IReadOnlyList<Showtime> showtimes,
        IReadOnlyList<Seat> seats,
        CancellationToken cancellationToken)
    {
        await using var db = CreateDbContext();

        db.Theaters.Add(theater);
        db.Movies.AddRange(movies);
        db.Rooms.AddRange(rooms);
        db.Showtimes.AddRange(showtimes);

        await db.SaveChangesAsync(cancellationToken);

        await using var inventoryDb = CreateInventoryDbContext();
        inventoryDb.Seats.AddRange(seats);
        await inventoryDb.SaveChangesAsync(cancellationToken);
    }

    private CatalogDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<CatalogDbContext>();
        options.UseCatalogDatabase(connectionString);
        return new CatalogDbContext(options.Options);
    }

    private InventoryDbContext CreateInventoryDbContext()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>();
        options.UseInventoryDatabase(connectionString);
        return new InventoryDbContext(options.Options);
    }
}
