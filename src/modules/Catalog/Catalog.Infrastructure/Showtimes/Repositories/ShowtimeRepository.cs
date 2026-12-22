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

    public async Task<List<Showtime>> GetByMovieIdAsync(Guid movieId, DateTime date, CancellationToken cancellationToken)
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
