using Catalog.Domain.Showtimes;

namespace Catalog.Application.Showtimes.Interfaces;

public interface IShowtimeRepository
{
    Task<Showtime?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<List<Showtime>> GetByMovieIdAsync(Guid movieId, DateOnly date, CancellationToken cancellationToken);
    /// <summary>Indica se o filme tem sessões agendadas que ainda não terminaram.</summary>
    Task<bool> HasUnfinishedByMovieIdAsync(Guid movieId, DateTimeOffset now, CancellationToken cancellationToken);
    Task<Showtime> CreateAsync(Showtime showtime, CancellationToken cancellationToken);
    Task CancelAsync(Showtime showtime, CancellationToken cancellationToken);
}
