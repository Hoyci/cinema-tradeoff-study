using Shared.Domain.Exceptions;
using Shared.Domain.Models;

namespace Catalog.Domain.Movies;

public enum MovieStatus
{
    Active,
    Archived
}

public enum AgeRating
{
    L,
    AGE10 = 10,
    AGE12 = 12,
    AGE14 = 14,
    AGE16 = 16,
    AGE18 = 18
}

public class Movie : Entity
{
    public string Title { get; private set; } = string.Empty;
    public string? OriginalTitle { get; private set; }
    public string? Synopsis { get; private set; }
    public int DurationMinutes { get; private set; }
    public List<string> Genres { get; private set; } = [];
    public DateOnly ReleaseDate { get; private set; }
    public MovieStatus Status { get; private set; } = MovieStatus.Active;
    public AgeRating AgeRating { get; private set; }

    private Movie() { }

    public static Movie Create(
        string title,
        string? originalTitle,
        string? synopsis,
        int durationMinutes,
        IEnumerable<string> genres,
        DateOnly releaseDate,
        AgeRating ageRating)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidInputException("Title is required.", nameof(title));
        if (durationMinutes <= 0)
            throw new InvalidInputException("Duration must be greater than zero.", nameof(durationMinutes));

        return new Movie
        {
            Title = title.Trim(),
            OriginalTitle = Normalize(originalTitle),
            Synopsis = Normalize(synopsis),
            DurationMinutes = durationMinutes,
            Genres = NormalizeGenres(genres),
            ReleaseDate = releaseDate,
            AgeRating = ageRating,
            Status = MovieStatus.Active
        };
    }

    public void Update(
        string? title,
        string? originalTitle,
        string? synopsis,
        int? durationMinutes,
        IEnumerable<string>? genres,
        DateOnly? releaseDate,
        AgeRating? ageRating)
    {
        if (title is not null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new InvalidInputException("Title is required.", nameof(title));

            Title = title.Trim();
        }

        if (originalTitle is not null)
            OriginalTitle = Normalize(originalTitle);

        if (synopsis is not null)
            Synopsis = Normalize(synopsis);

        if (durationMinutes is not null)
        {
            if (durationMinutes.Value <= 0)
                throw new InvalidInputException("Duration must be greater than zero.", nameof(durationMinutes));

            DurationMinutes = durationMinutes.Value;
        }

        if (genres is not null)
            Genres = NormalizeGenres(genres);

        if (releaseDate is not null)
            ReleaseDate = releaseDate.Value;

        if (ageRating is not null)
            AgeRating = ageRating.Value;
    }

    public void Archive()
    {
        Status = MovieStatus.Archived;
    }

    public void Activate()
    {
        Status = MovieStatus.Active;
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static List<string> NormalizeGenres(IEnumerable<string> genres) =>
        genres
            .Where(genre => !string.IsNullOrWhiteSpace(genre))
            .Select(genre => genre.Trim())
            .Distinct()
            .ToList();
}
