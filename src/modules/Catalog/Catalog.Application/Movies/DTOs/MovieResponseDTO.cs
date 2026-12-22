using Catalog.Domain.Movies;

namespace Catalog.Application.Movies.DTOs;

public sealed class MovieResponseDTO
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string? OriginalTitle { get; init; }
    public required string? Synopsis { get; init; }
    public required int DurationMinutes { get; init; }
    public required List<string> Genres { get; init; }
    public required DateOnly ReleaseDate { get; init; }
    public required MovieStatus Status { get; init; }
    public required AgeRating AgeRating { get; init; }

    public static MovieResponseDTO From(Movie movie) => new()
    {
        Id = movie.Id,
        Title = movie.Title,
        OriginalTitle = movie.OriginalTitle,
        Synopsis = movie.Synopsis,
        DurationMinutes = movie.DurationMinutes,
        Genres = movie.Genres,
        ReleaseDate = movie.ReleaseDate,
        Status = movie.Status,
        AgeRating = movie.AgeRating
    };
}
