namespace Catalog.Application.Movies.DTOs;

public sealed class UpdateMovieDTO
{
    public required Guid Id { get; set; }
    public string? Title { get; set; }
    public string? OriginalTitle { get; set; }
    public string? Synopsis { get; set; }
    public int? DurationMinutes { get; set; }
    public List<string>? Genres { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public Catalog.Domain.Movies.AgeRating? AgeRating { get; set; }
}
