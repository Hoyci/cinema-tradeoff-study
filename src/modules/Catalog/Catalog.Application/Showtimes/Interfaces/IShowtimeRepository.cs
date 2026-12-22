using Catalog.Domain.Showtimes;

namespace Catalog.Application.Showtimes.Interfaces;

public interface IShowtimeRepository
{
    Task<Showtime?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<List<Showtime>> GetByMovieIdAsync(Guid movieId, DateTime date, CancellationToken cancellationToken);
    Task<Showtime> CreateAsync(Showtime showtime, CancellationToken cancellationToken);
    Task CancelAsync(Showtime showtime, CancellationToken cancellationToken);
}
