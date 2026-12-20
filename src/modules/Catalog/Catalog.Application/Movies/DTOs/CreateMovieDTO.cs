namespace Catalog.Application.Movies.DTOs;

public sealed class CreateMovieDTO
{
    public required string Title { get; set; }
    public string? OriginalTitle { get; set; }
    public required string Synopsis { get; set; }
    public required int DurationMinutes { get; set; }
    public required List<string> Genres { get; set; } = [];
    public DateOnly ReleaseDate { get; set; }
    public Catalog.Domain.Movies.AgeRating AgeRating { get; set; }
}
