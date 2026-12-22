using Catalog.Domain.Movies;
using Catalog.Domain.Showtimes;
using Catalog.Domain.Theaters;
using Catalog.Seed;

const int oldMovieCount = 90;
const int recentMovieCount = 10;
const int roomCount = 5;
const int upcomingShowtimeCount = 10;

var options = SeedOptions.Parse(args);
using var cancellation = new CancellationTokenSource();

Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellation.Cancel();
};

try
{
    var today = DateOnly.FromDateTime(DateTime.UtcNow);
    var store = new SeedStore(options.ConnectionString);

    if (!options.DryRun)
    {
        await store.EnsureSchemaAsync(cancellation.Token);

        if (options.MigrateOnly)
        {
            Console.WriteLine("Migrations aplicadas.");
            return 0;
        }

        await store.ResetAsync(options.Force, cancellation.Token);
    }

    Console.WriteLine("Lendo dados públicos do IMDb...");

    var selection = await new ImdbDatasetReader().ReadAsync(
        options.DatasetUrl,
        today,
        oldMovieCount,
        recentMovieCount,
        cancellation.Token);

    if (selection.Old.Count != oldMovieCount || selection.Recent.Count != recentMovieCount)
        throw new InvalidOperationException(
            $"Não foi possível selecionar {oldMovieCount} filmes antigos e {recentMovieCount} filmes em cartaz.");

    var random = new Random(20261219);
    var movies = new List<Movie>(oldMovieCount + recentMovieCount);
    movies.AddRange(selection.Old.Select(movie => MovieFactory.Create(movie, false, today, random)));
    movies.AddRange(selection.Recent.Select(movie => MovieFactory.Create(movie, true, today, random)));

    var theater = Theater.Create("Cinema Central", "Brasília, DF");
    var rooms = RoomFactory.Create(theater.Id, roomCount);
    var seats = SeatFactory.Create(rooms);
    var showtimes = ShowtimeFactory.Create(
        movies.Take(oldMovieCount).ToList(),
        movies.Skip(oldMovieCount).ToList(),
        rooms,
        today,
        random,
        upcomingShowtimeCount);

    if (options.DryRun)
    {
        Console.WriteLine($"Dry-run: {movies.Count} filmes, {rooms.Count} salas, {seats.Count} assentos, {showtimes.Count} sessões. Nada foi gravado.");
    }
    else
    {
        await store.SaveAsync(theater, movies, rooms, showtimes, seats, cancellation.Token);
        Console.WriteLine($"Seed concluído: {movies.Count} filmes, {rooms.Count} salas, {seats.Count} assentos, {showtimes.Count} sessões.");
    }

    return 0;
}
catch (OperationCanceledException)
{
    Console.Error.WriteLine("Operação cancelada.");
    return 130;
}
catch (Exception exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}
