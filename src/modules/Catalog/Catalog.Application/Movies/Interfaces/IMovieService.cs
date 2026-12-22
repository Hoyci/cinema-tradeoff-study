using Catalog.Application.Movies.DTOs;

namespace Catalog.Application.Movies.Interfaces;

public interface IMovieService
{
    Task<List<MovieResponseDTO>> GetMoviesAsync(CancellationToken cancellationToken);
    Task<MovieResponseDTO?> GetMovieByIdAsync(Guid movieId, CancellationToken cancellationToken);
    Task<MovieResponseDTO> CreateMovieAsync(CreateMovieDTO movieDto, CancellationToken cancellationToken);
    Task UpdateMovieAsync(UpdateMovieDTO movieDto, CancellationToken cancellationToken);
    Task RemoveMovieAsync(Guid movieId, CancellationToken cancellationToken);
}
