using Catalog.Application.Showtimes.Exceptions;
using Catalog.Application.Showtimes.Interfaces;
using Catalog.Domain.Showtimes;
using Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Catalog.Infrastructure.Showtimes.Repositories;

public sealed class ShowtimeRepository(CatalogDbContext dbContext) : IShowtimeRepository
{
    public async Task<Showtime?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Showtimes
            .AsNoTracking()
            .FirstOrDefaultAsync(showtime => showtime.Id == id && showtime.DateDeleted == null, cancellationToken);
    }

    public async Task<List<Showtime>> GetByMovieIdAsync(Guid movieId, DateOnly date, CancellationToken cancellationToken)
    {
        var start = CinemaTimeZone.StartOfDay(date);
        var end = CinemaTimeZone.StartOfDay(date.AddDays(1));

        return await dbContext.Showtimes
            .AsNoTracking()
            .Where(showtime => showtime.DateDeleted == null
                && showtime.MovieId == movieId
                && showtime.StartsAt >= start
                && showtime.StartsAt < end)
            .OrderBy(showtime => showtime.StartsAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasUnfinishedByMovieIdAsync(Guid movieId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        return await dbContext.Showtimes
            .AnyAsync(showtime => showtime.DateDeleted == null
                && showtime.MovieId == movieId
                && showtime.Status == ShowtimeStatus.Scheduled
                && showtime.EndsAt > now, cancellationToken);
    }

    public async Task<Showtime> CreateAsync(Showtime showtime, CancellationToken cancellationToken)
    {
        try
        {
            dbContext.Showtimes.Add(showtime);
            await dbContext.SaveChangesAsync(cancellationToken);
            return showtime;
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.ExclusionViolation,
            ConstraintName: "no_overlap"
        })
        {
            throw new ShowtimeOverlapException(exception);
        }
    }

    public async Task CancelAsync(Showtime showtime, CancellationToken cancellationToken)
    {
        dbContext.Showtimes.Update(showtime);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
