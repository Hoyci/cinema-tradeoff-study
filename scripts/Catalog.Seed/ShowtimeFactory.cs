using Catalog.Domain.Movies;
using Catalog.Domain.Rooms;
using Catalog.Domain.Showtimes;

namespace Catalog.Seed;

public static class ShowtimeFactory
{
    private static readonly ShowtimeFormat[] Formats =
    [
        ShowtimeFormat.TwoD,
        ShowtimeFormat.ThreeD,
        ShowtimeFormat.Imax,
        ShowtimeFormat.Vip
    ];

    private static readonly ShowtimeLanguage[] Languages =
    [
        ShowtimeLanguage.Original,
        ShowtimeLanguage.Portuguese,
        ShowtimeLanguage.Dubbed
    ];

    public static List<Showtime> Create(
        IReadOnlyList<Movie> oldMovies,
        IReadOnlyList<Movie> recentMovies,
        IReadOnlyList<Room> rooms,
        DateOnly today,
        Random random,
        int upcomingShowtimeCount)
    {
        if (recentMovies.Count == 0)
            throw new InvalidOperationException("Nenhum filme em cartaz foi selecionado.");
        if (rooms.Count == 0)
            throw new InvalidOperationException("Nenhuma sala foi criada.");

        var showtimes = new List<Showtime>();

        foreach (var movie in oldMovies)
        {
            showtimes.Add(BuildWithoutOverlap(showtimes, () =>
                Build(movie, rooms[random.Next(rooms.Count)], today.AddDays(-random.Next(1, 91)), random)));
        }

        for (var index = 0; index < upcomingShowtimeCount; index++)
        {
            var movie = recentMovies[index % recentMovies.Count];
            showtimes.Add(BuildWithoutOverlap(showtimes, () =>
                Build(movie, rooms[random.Next(rooms.Count)], today.AddDays(random.Next(0, 30)), random)));
        }

        return showtimes;
    }

    // Sorteia de novo enquanto colidir com outra sessão da mesma sala (constraint no_overlap).
    private static Showtime BuildWithoutOverlap(IReadOnlyList<Showtime> existing, Func<Showtime> build)
    {
        Showtime candidate;
        do
        {
            candidate = build();
        }
        while (existing.Any(other => other.RoomId == candidate.RoomId
            && candidate.StartsAt < other.EndsAt
            && other.StartsAt < candidate.EndsAt));

        return candidate;
    }

    private static Showtime Build(Movie movie, Room room, DateOnly day, Random random)
    {
        var startsAt = new DateTimeOffset(day.ToDateTime(new TimeOnly(random.Next(10, 22), 0)), TimeSpan.Zero);
        var amount = 20m + random.Next(0, 40);

        return Showtime.Create(
            movie,
            room,
            startsAt,
            Formats[random.Next(Formats.Length)],
            Languages[random.Next(Languages.Length)],
            new Money(amount, "BRL"),
            new FixedTimeProvider(startsAt.AddDays(-1)));
    }

    // O seed também cria sessões passadas: finge que cada uma foi agendada na véspera.
    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
