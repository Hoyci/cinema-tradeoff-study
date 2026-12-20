using Catalog.Application.Movies.DTOs;
using Catalog.Domain.Movies;

namespace Catalog.Application.Movies.Interfaces;

public interface IMovieService
{
    Task<List<Movie>> GetMoviesAsync(CancellationToken cancellationToken);
    Task<Movie?> GetMovieByIdAsync(Guid movieId, CancellationToken cancellationToken);
    Task<Movie> CreateMovieAsync(CreateMovieDTO movieDto, CancellationToken cancellationToken);
    Task UpdateMovieAsync(UpdateMovieDTO movieDto, CancellationToken cancellationToken);
    Task RemoveMovieAsync(Guid movieId, CancellationToken cancellationToken);
}
