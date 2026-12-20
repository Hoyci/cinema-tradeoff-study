using Catalog.Application.Theaters.Interfaces;
using Catalog.Domain.Theaters;
using Catalog.Infrastructure.Theaters.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Theaters.Repositories;

public sealed class TheaterRepository(TheaterDbContext dbContext) : ITheaterRepository
{
    public async Task<List<Theater>> GetTheatersAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Theaters
            .AsNoTracking()
            .Where(theater => theater.DateDeleted == null)
            .OrderBy(theater => theater.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Theater?> GetTheaterByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Theaters
            .AsNoTracking()
            .FirstOrDefaultAsync(theater => theater.Id == id && theater.DateDeleted == null, cancellationToken);
    }

    public async Task<Theater> CreateTheaterAsync(Theater theater, CancellationToken cancellationToken)
    {
        dbContext.Theaters.Add(theater);
        await dbContext.SaveChangesAsync(cancellationToken);
        return theater;
    }
}
