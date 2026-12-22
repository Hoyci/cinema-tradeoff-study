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
    IRoomRepository roomRepository,
    TimeProvider timeProvider) : IShowtimeService
{
    public async Task<ShowtimeResponseDTO?> GetShowtimeByIdAsync(Guid showtimeId, CancellationToken cancellationToken)
    {
        var showtime = await showtimeRepository.GetByIdAsync(showtimeId, cancellationToken);
        return showtime is null ? null : ShowtimeResponseDTO.From(showtime);
    }

    public async Task<List<ShowtimeResponseDTO>> GetShowtimesByMovieIdAsync(Guid movieId, DateOnly date, CancellationToken cancellationToken)
    {
        var showtimes = await showtimeRepository.GetByMovieIdAsync(movieId, date, cancellationToken);
        return showtimes.Select(ShowtimeResponseDTO.From).ToList();
    }

    public async Task<ShowtimeResponseDTO> CreateShowtimeAsync(CreateShowtimeDTO dto, CancellationToken cancellationToken)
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
            new Money(dto.BasePriceAmount, dto.Currency),
            timeProvider);

        await showtimeRepository.CreateAsync(showtime, cancellationToken);
        return ShowtimeResponseDTO.From(showtime);
    }

    public async Task CancelShowtimeAsync(Guid showtimeId, CancellationToken cancellationToken)
    {
        var showtime = await showtimeRepository.GetByIdAsync(showtimeId, cancellationToken)
            ?? throw new NotFoundException(nameof(Showtime), showtimeId);
        showtime.Cancel();

        await showtimeRepository.CancelAsync(showtime, cancellationToken);
    }
}
