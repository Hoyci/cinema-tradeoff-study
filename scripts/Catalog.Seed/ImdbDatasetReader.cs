using System.IO.Compression;

namespace Catalog.Seed;

public sealed record ImdbMovie(
    string Id,
    string PrimaryTitle,
    string OriginalTitle,
    int StartYear,
    int RuntimeMinutes,
    IReadOnlyList<string> Genres);

public sealed record ImdbSelection(List<ImdbMovie> Old, List<ImdbMovie> Recent);

public sealed class ImdbDatasetReader
{
    public async Task<ImdbSelection> ReadAsync(
        string url,
        DateOnly today,
        int oldCount,
        int recentCount,
        CancellationToken cancellationToken)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(15) };
        await using var stream = await client.GetStreamAsync(url, cancellationToken);
        await using var gzip = new GZipStream(stream, CompressionMode.Decompress);
        using var reader = new StreamReader(gzip);

        await reader.ReadLineAsync(cancellationToken);

        var old = new List<ImdbMovie>();
        var recent = new List<ImdbMovie>();
        var fallback = new List<ImdbMovie>();

        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            if (old.Count >= oldCount && recent.Count >= recentCount)
                break;

            var columns = line.Split('\t');
            if (columns.Length < 9 || columns[1] != "movie" || columns[4] == "1")
                continue;

            if (!int.TryParse(columns[5], out var year))
                continue;

            if (!int.TryParse(columns[7], out var runtime))
                runtime = 100;

            var title = Clean(columns[2]);
            var originalTitle = Clean(columns[3]);
            if (string.IsNullOrWhiteSpace(title))
                continue;

            IReadOnlyList<string> genres = columns[8] == "\\N"
                ? Array.Empty<string>()
                : columns[8].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            var movie = new ImdbMovie(columns[0], title, originalTitle, year, runtime, genres);

            if (fallback.Count < recentCount)
                fallback.Add(movie);

            if (year <= today.Year - 1 && old.Count < oldCount)
                old.Add(movie);
            else if (year == today.Year && recent.Count < recentCount)
                recent.Add(movie);
        }

        if (recent.Count < recentCount)
        {
            recent.AddRange(fallback
                .Where(m => !old.Contains(m) && !recent.Contains(m))
                .Take(recentCount - recent.Count));
        }

        return new ImdbSelection(old, recent);
    }

    private static string Clean(string value) => value == "\\N" ? string.Empty : value;
}
