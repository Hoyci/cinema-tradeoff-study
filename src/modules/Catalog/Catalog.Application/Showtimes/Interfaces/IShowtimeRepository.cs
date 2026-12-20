using Catalog.Domain.Showtimes;

namespace Catalog.Application.Showtimes.Interfaces;

public interface IShowtimeRepository
{
    Task<Showtime?> GetShowtimeByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<List<Showtime>> GetShowtimesByMovieIdAsync(Guid movieId, DateTime date, CancellationToken cancellationToken);
    Task<Showtime> CreateShowtimeAsync(Showtime showtime, CancellationToken cancellationToken);
    Task CancelShowtimeAsync(Showtime showtime, CancellationToken cancellationToken);
}
