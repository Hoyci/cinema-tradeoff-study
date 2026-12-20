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
            showtimes.Add(Build(movie, rooms[random.Next(rooms.Count)], today.AddDays(-random.Next(1, 91)), random));
        }

        for (var index = 0; index < upcomingShowtimeCount; index++)
        {
            var movie = recentMovies[index % recentMovies.Count];
            showtimes.Add(Build(movie, rooms[random.Next(rooms.Count)], today.AddDays(random.Next(0, 30)), random));
        }

        return showtimes;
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
            new Money(amount, "BRL"));
    }
}
