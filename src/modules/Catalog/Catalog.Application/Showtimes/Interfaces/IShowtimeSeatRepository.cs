using Catalog.Domain.Showtimes;

namespace Catalog.Application.Showtimes.Interfaces;

public interface IShowtimeSeatRepository
{
    Task<List<ShowtimeSeat>> GetByShowtimeIdAsync(Guid showtimeId, CancellationToken cancellationToken);
    Task<IEnumerable<ShowtimeSeat>> AddMultiplesAsync(IEnumerable<ShowtimeSeat> seats, CancellationToken cancellationToken);
    Task UpdateMultiplesAsync(IEnumerable<ShowtimeSeat> seats, CancellationToken cancellationToken);
}
