using Catalog.Application.Movies.Interfaces;
using Catalog.Application.Rooms.Interfaces;
using Catalog.Application.Showtimes.DTOs;
using Catalog.Application.Showtimes.Interfaces;
using Catalog.Domain.Movies;
using Catalog.Domain.Rooms;
using Catalog.Domain.Showtimes;
using Shared.Domain.Exceptions;

namespace Catalog.Application.Showtimes.Services;

public sealed class ShowtimeService(
    IShowtimeRepository showtimeRepository,
    IMovieRepository movieRepository,
    IRoomRepository roomRepository) : IShowtimeService
{
    public async Task<Showtime?> GetShowtimeByIdAsync(Guid showtimeId, CancellationToken cancellationToken)
    {
        return await showtimeRepository.GetByIdAsync(showtimeId, cancellationToken);
    }

    public async Task<List<Showtime>> GetShowtimesByMovieIdAsync(Guid movieId, DateTime date, CancellationToken cancellationToken)
    {
        return await showtimeRepository.GetByMovieIdAsync(movieId, date, cancellationToken);
    }

    public async Task<Showtime> CreateShowtimeAsync(CreateShowtimeDTO dto, CancellationToken cancellationToken)
    {
        var movie = await movieRepository.GetMovieByIdAsync(dto.MovieId, cancellationToken)
            ?? throw new NotFoundException(nameof(Movie), dto.MovieId);
        var room = await roomRepository.GetRoomByIdAsync(dto.RoomId, cancellationToken)
            ?? throw new NotFoundException(nameof(Room), dto.RoomId);

        var showtime = Showtime.Create(
            movie,
            room,
            dto.StartsAt,
            dto.Format,
            dto.Language,
            new Money(dto.BasePriceAmount, dto.Currency));

        return await showtimeRepository.CreateAsync(showtime, cancellationToken);
    }

    public async Task CancelShowtimeAsync(Guid showtimeId, CancellationToken cancellationToken)
    {
        var showtime = await showtimeRepository.GetByIdAsync(showtimeId, cancellationToken)
            ?? throw new NotFoundException(nameof(Showtime), showtimeId);
        showtime.Cancel();

        await showtimeRepository.CancelAsync(showtime, cancellationToken);
    }
}
