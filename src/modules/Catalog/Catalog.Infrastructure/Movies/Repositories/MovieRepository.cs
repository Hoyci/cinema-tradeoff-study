using Catalog.Application.Movies.Interfaces;
using Catalog.Domain.Movies;
using Catalog.Infrastructure.Movies.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Movies.Repositories;

public sealed class MovieRepository(MovieDbContext dbContext) : IMovieRepository
{
    public async Task<List<Movie>> GetMoviesAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Movies
            .AsNoTracking()
            .Where(movie => movie.DateDeleted == null && movie.Status == MovieStatus.Active)
            .OrderBy(movie => movie.ReleaseDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Movie?> GetMovieByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Movies
            .AsNoTracking()
            .FirstOrDefaultAsync(movie => movie.Id == id && movie.DateDeleted == null, cancellationToken);
    }

    public async Task<Movie> CreateMovieAsync(Movie movie, CancellationToken cancellationToken)
    {
        dbContext.Movies.Add(movie);
        await dbContext.SaveChangesAsync(cancellationToken);
        return movie;
    }

    public async Task UpdateMovieAsync(Movie movie, CancellationToken cancellationToken)
    {
        dbContext.Movies.Update(movie);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveMovieAsync(Movie movie, CancellationToken cancellationToken)
    {
        dbContext.Movies.Update(movie);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
