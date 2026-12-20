using Catalog.Application.Movies.Interfaces;
using Catalog.Application.Rooms.Interfaces;
using Catalog.Application.Showtimes.DTOs;
using Catalog.Application.Showtimes.Interfaces;
using Catalog.Domain.Showtimes;

namespace Catalog.Application.Showtimes.Services;

public sealed class ShowtimeService(
    IShowtimeRepository showtimeRepository,
    IShowtimeSeatRepository showtimeSeatRepository,
    IMovieRepository movieRepository,
    IRoomRepository roomRepository) : IShowtimeService
{
    public async Task<Showtime?> GetShowtimeByIdAsync(Guid showtimeId, CancellationToken cancellationToken)
    {
        return await showtimeRepository.GetShowtimeByIdAsync(showtimeId, cancellationToken);
    }

    public async Task<List<Showtime>> GetShowtimesByMovieIdAsync(Guid movieId, DateTime date, CancellationToken cancellationToken)
    {
        return await showtimeRepository.GetShowtimesByMovieIdAsync(movieId, date, cancellationToken);
    }

    public async Task<Showtime> CreateShowtimeAsync(CreateShowtimeDTO dto, CancellationToken cancellationToken)
    {
        var movie = await movieRepository.GetMovieByIdAsync(dto.MovieId, cancellationToken)
            ?? throw new InvalidOperationException("Movie not found.");
        var room = await roomRepository.GetRoomByIdAsync(dto.RoomId, cancellationToken)
            ?? throw new InvalidOperationException("Room not found.");

        var showtime = Showtime.Create(
            movie,
            room,
            dto.StartsAt,
            dto.Format,
            dto.Language,
            new Money(dto.BasePriceAmount, dto.Currency));

        var createdShowtime = await showtimeRepository.CreateShowtimeAsync(showtime, cancellationToken);

        var seats = room.Seats
            .Select(seat => ShowtimeSeat.Create(createdShowtime.Id, seat.Id))
            .ToList();

        await showtimeSeatRepository.AddMultiplesAsync(seats, cancellationToken);
        return createdShowtime;
    }

    public async Task CancelShowtimeAsync(Guid showtimeId, CancellationToken cancellationToken)
    {
        var showtime = await showtimeRepository.GetShowtimeByIdAsync(showtimeId, cancellationToken)
            ?? throw new InvalidOperationException("Showtime not found.");
        showtime.Cancel();

        var seats = await showtimeSeatRepository.GetByShowtimeIdAsync(showtimeId, cancellationToken);
        foreach (var seat in seats)
            seat.Cancel();

        await showtimeSeatRepository.UpdateMultiplesAsync(seats, cancellationToken);
        await showtimeRepository.CancelShowtimeAsync(showtime, cancellationToken);
    }
}
