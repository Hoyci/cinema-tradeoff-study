using Catalog.Application.Movies.DTOs;
using Catalog.Application.Movies.Interfaces;
using Catalog.Domain.Movies;
using Shared.Domain.Exceptions;

namespace Catalog.Application.Movies.Services;

public sealed class MovieService(IMovieRepository repository) : IMovieService
{
    public async Task<List<Movie>> GetMoviesAsync(CancellationToken cancellationToken)
    {
        return await repository.GetMoviesAsync(cancellationToken);
    }

    public async Task<Movie?> GetMovieByIdAsync(Guid movieId, CancellationToken cancellationToken)
    {
        return await repository.GetMovieByIdAsync(movieId, cancellationToken);
    }

    public async Task<Movie> CreateMovieAsync(CreateMovieDTO movieDto, CancellationToken cancellationToken)
    {
        var movie = Movie.Create(
            movieDto.Title,
            movieDto.OriginalTitle,
            movieDto.Synopsis,
            movieDto.DurationMinutes,
            movieDto.Genres,
            movieDto.ReleaseDate,
            movieDto.AgeRating);

        return await repository.CreateMovieAsync(movie, cancellationToken);
    }

    public async Task UpdateMovieAsync(UpdateMovieDTO movieDto, CancellationToken cancellationToken)
    {
        var movie = await repository.GetMovieByIdAsync(movieDto.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Movie), movieDto.Id);

        movie.Update(
            movieDto.Title,
            movieDto.OriginalTitle,
            movieDto.Synopsis,
            movieDto.DurationMinutes,
            movieDto.Genres,
            movieDto.ReleaseDate,
            movieDto.AgeRating);

        await repository.UpdateMovieAsync(movie, cancellationToken);
    }

    public async Task RemoveMovieAsync(Guid movieId, CancellationToken cancellationToken)
    {
        var movie = await repository.GetMovieByIdAsync(movieId, cancellationToken)
            ?? throw new NotFoundException(nameof(Movie), movieId);

        movie.Archive();
        movie.Disable();
        await repository.RemoveMovieAsync(movie, cancellationToken);
    }
}
