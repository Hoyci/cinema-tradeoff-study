using Catalog.Application.Showtimes.DTOs;

namespace Catalog.Application.Showtimes.Interfaces;

public interface IShowtimeService
{
    Task<ShowtimeResponseDTO?> GetShowtimeByIdAsync(Guid showtimeId, CancellationToken cancellationToken);
    Task<List<ShowtimeResponseDTO>> GetShowtimesByMovieIdAsync(Guid movieId, DateOnly date, CancellationToken cancellationToken);
    Task<ShowtimeResponseDTO> CreateShowtimeAsync(CreateShowtimeDTO dto, CancellationToken cancellationToken);
    Task CancelShowtimeAsync(Guid showtimeId, CancellationToken cancellationToken);
}
