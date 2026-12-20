using Catalog.Application.Showtimes.Interfaces;
using Catalog.Domain.Showtimes;
using Catalog.Infrastructure.Showtimes.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Showtimes.Repositories;

public sealed class ShowtimeSeatRepository(ShowtimeSeatDbContext dbContext) : IShowtimeSeatRepository
{
    public async Task<List<ShowtimeSeat>> GetByShowtimeIdAsync(Guid showtimeId, CancellationToken cancellationToken)
    {
        return await dbContext.ShowtimeSeats
            .Where(seat => seat.ShowtimeId == showtimeId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ShowtimeSeat>> AddMultiplesAsync(IEnumerable<ShowtimeSeat> seats, CancellationToken cancellationToken)
    {
        var seatList = seats.ToList();
        dbContext.ShowtimeSeats.AddRange(seatList);
        await dbContext.SaveChangesAsync(cancellationToken);
        return seatList;
    }

    public async Task UpdateMultiplesAsync(IEnumerable<ShowtimeSeat> seats, CancellationToken cancellationToken)
    {
        dbContext.ShowtimeSeats.UpdateRange(seats);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
