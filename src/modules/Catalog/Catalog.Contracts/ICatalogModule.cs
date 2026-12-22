namespace Catalog.Contracts;

/// <summary>O que os outros módulos podem pedir ao Catalog. Eles só devem referenciar este projeto.</summary>
public interface ICatalogModule
{
    Task<bool> RoomExistsAsync(Guid roomId, CancellationToken cancellationToken);
    Task<ShowtimeContract?> GetShowtimeAsync(Guid showtimeId, CancellationToken cancellationToken);
}
