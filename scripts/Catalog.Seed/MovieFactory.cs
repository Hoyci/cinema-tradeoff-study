using Catalog.Domain.Movies;

namespace Catalog.Seed;

public static class MovieFactory
{
    private static readonly AgeRating[] Ratings =
    [
        AgeRating.L,
        AgeRating.AGE10,
        AgeRating.AGE12,
        AgeRating.AGE14,
        AgeRating.AGE16,
        AgeRating.AGE18
    ];

    public static Movie Create(ImdbMovie source, bool recent, DateOnly today, Random random)
    {
        var releaseDate = recent
            ? today.AddDays(-random.Next(0, 30))
            : new DateOnly(source.StartYear, random.Next(1, 13), random.Next(1, 28));

        var synopsis = $"Sinopse gerada automaticamente a partir dos dados públicos do IMDb para {source.PrimaryTitle} ({source.Id}).";

        return Movie.Create(
            Trim(source.PrimaryTitle, 200),
            string.IsNullOrWhiteSpace(source.OriginalTitle) ? null : Trim(source.OriginalTitle, 200),
            Trim(synopsis, 2000),
            source.RuntimeMinutes > 0 ? source.RuntimeMinutes : 100,
            source.Genres.Take(5),
            releaseDate,
            Ratings[random.Next(Ratings.Length)]);
    }

    private static string Trim(string value, int max) => value.Length <= max ? value : value[..max];
}
