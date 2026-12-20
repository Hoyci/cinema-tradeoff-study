using Catalog.Application.Showtimes.DTOs;
using Catalog.Domain.Showtimes;

namespace Catalog.Application.Showtimes.Interfaces;

public interface IShowtimeService
{
    Task<Showtime?> GetShowtimeByIdAsync(Guid showtimeId, CancellationToken cancellationToken);
    Task<List<Showtime>> GetShowtimesByMovieIdAsync(Guid movieId, DateTime date, CancellationToken cancellationToken);
    Task<Showtime> CreateShowtimeAsync(CreateShowtimeDTO dto, CancellationToken cancellationToken);
    Task CancelShowtimeAsync(Guid showtimeId, CancellationToken cancellationToken);
}
