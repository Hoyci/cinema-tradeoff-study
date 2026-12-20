using Catalog.Domain.Theaters;

namespace Catalog.Application.Theaters.Interfaces;

public interface ITheaterRepository
{
    Task<List<Theater>> GetTheatersAsync(CancellationToken cancellationToken);
    Task<Theater?> GetTheaterByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Theater> CreateTheaterAsync(Theater theater, CancellationToken cancellationToken);
}
