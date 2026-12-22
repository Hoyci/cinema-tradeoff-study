using Catalog.Domain.Movies;
using Catalog.Domain.Rooms;
using Catalog.Domain.Showtimes;
using Catalog.Domain.Theaters;
using Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Seed;

public sealed class SeedStore(string connectionString)
{
    private const string DeleteSql = """
        DELETE FROM catalog.showtimes;
        DELETE FROM catalog.room_seats;
        DELETE FROM catalog.rooms;
        DELETE FROM catalog.theaters;
        DELETE FROM catalog.movies;
        """;

    public async Task EnsureSchemaAsync(CancellationToken cancellationToken)
    {
        await using var db = CreateDbContext();
        await db.Database.MigrateAsync(cancellationToken);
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
        CancellationToken cancellationToken)
    {
        await using var db = CreateDbContext();

        db.Theaters.Add(theater);
        db.Movies.AddRange(movies);
        db.Rooms.AddRange(rooms);
        db.Showtimes.AddRange(showtimes);

        await db.SaveChangesAsync(cancellationToken);
    }

    private CatalogDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<CatalogDbContext>();
        options.UseCatalogDatabase(connectionString);
        return new CatalogDbContext(options.Options);
    }
}
