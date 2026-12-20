using Catalog.Domain.Movies;

namespace Catalog.Application.Movies.Interfaces;

public interface IMovieRepository
{
    Task<List<Movie>> GetMoviesAsync(CancellationToken cancellationToken);
    Task<Movie?> GetMovieByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Movie> CreateMovieAsync(Movie movie, CancellationToken cancellationToken);
    Task UpdateMovieAsync(Movie movie, CancellationToken cancellationToken);
    Task RemoveMovieAsync(Movie movie, CancellationToken cancellationToken);
}
