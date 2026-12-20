using Catalog.Application.Showtimes.Interfaces;
using Catalog.Domain.Showtimes;
using Catalog.Infrastructure.Showtimes.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Showtimes.Repositories;

public sealed class ShowtimeRepository(ShowtimeDbContext dbContext) : IShowtimeRepository
{
    public async Task<Showtime?> GetShowtimeByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Showtimes
            .AsNoTracking()
            .FirstOrDefaultAsync(showtime => showtime.Id == id && showtime.DateDeleted == null, cancellationToken);
    }

    public async Task<List<Showtime>> GetShowtimesByMovieIdAsync(Guid movieId, DateTime date, CancellationToken cancellationToken)
    {
        var start = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
        var end = start.AddDays(1);

        return await dbContext.Showtimes
            .AsNoTracking()
            .Where(showtime => showtime.DateDeleted == null
                && showtime.MovieId == movieId
                && showtime.StartsAt >= new DateTimeOffset(start)
                && showtime.StartsAt < new DateTimeOffset(end))
            .OrderBy(showtime => showtime.StartsAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Showtime> CreateShowtimeAsync(Showtime showtime, CancellationToken cancellationToken)
    {
        dbContext.Showtimes.Add(showtime);
        await dbContext.SaveChangesAsync(cancellationToken);
        return showtime;
    }

    public async Task CancelShowtimeAsync(Showtime showtime, CancellationToken cancellationToken)
    {
        dbContext.Showtimes.Update(showtime);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
