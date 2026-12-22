using Catalog.Application.Movies.DTOs;
using Catalog.Application.Movies.Interfaces;
using Catalog.Application.Showtimes.Interfaces;
using Catalog.Domain.Movies;
using Shared.Domain.Exceptions;

namespace Catalog.Application.Movies.Services;

public sealed class MovieService(
    IMovieRepository repository,
    IShowtimeRepository showtimeRepository,
    TimeProvider timeProvider) : IMovieService
{
    public async Task<List<MovieResponseDTO>> GetMoviesAsync(CancellationToken cancellationToken)
    {
        var movies = await repository.GetMoviesAsync(cancellationToken);
        return movies.Select(MovieResponseDTO.From).ToList();
    }

    public async Task<MovieResponseDTO?> GetMovieByIdAsync(Guid movieId, CancellationToken cancellationToken)
    {
        var movie = await repository.GetMovieByIdAsync(movieId, cancellationToken);
        return movie is null ? null : MovieResponseDTO.From(movie);
    }

    public async Task<MovieResponseDTO> CreateMovieAsync(CreateMovieDTO movieDto, CancellationToken cancellationToken)
    {
        var movie = Movie.Create(
            movieDto.Title,
            movieDto.OriginalTitle,
            movieDto.Synopsis,
            movieDto.DurationMinutes,
            movieDto.Genres,
            movieDto.ReleaseDate,
            movieDto.AgeRating);

        await repository.CreateMovieAsync(movie, cancellationToken);
        return MovieResponseDTO.From(movie);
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

        // Cancelar sessões afeta quem já comprou ingresso, então precisa ser uma ação explícita.
        if (await showtimeRepository.HasUnfinishedByMovieIdAsync(movieId, timeProvider.GetUtcNow(), cancellationToken))
            throw new BusinessRuleException("Movie has scheduled showtimes. Cancel them before removing it.");

        movie.Archive();
        movie.Disable();
        await repository.RemoveMovieAsync(movie, cancellationToken);
    }
}
