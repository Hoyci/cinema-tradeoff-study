using Catalog.Application.Rooms.DTOs;
using Catalog.Application.Rooms.Interfaces;
using Catalog.Application.Theaters.Interfaces;
using Catalog.Domain.Rooms;

namespace Catalog.Application.Rooms.Services;

public sealed class RoomService(
    IRoomRepository repository,
    ITheaterRepository theaterRepository) : IRoomService
{
    public async Task<Room?> GetRoomByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await repository.GetRoomByIdAsync(id, cancellationToken);
    }

    public async Task<Room> CreateRoomAsync(CreateRoomDTO roomDto, CancellationToken cancellationToken)
    {
        var theater = await theaterRepository.GetTheaterByIdAsync(roomDto.TheaterId, cancellationToken)
            ?? throw new InvalidOperationException("Theater not found.");

        var room = Room.Create(theater.Id, roomDto.Name, roomDto.Type);
        return await repository.CreateRoomAsync(room, cancellationToken);
    }

    public async Task ConfigureSeatsAsync(Guid roomId, ConfigureSeatsDTO dto, CancellationToken cancellationToken)
    {
        var room = await repository.GetRoomByIdAsync(roomId, cancellationToken)
            ?? throw new InvalidOperationException("Room not found.");

        room.ConfigureSeats(dto.Seats.Select(seat => new RoomSeat(seat.Row, seat.Number, seat.Type)));
        await repository.ConfigureSeatsAsync(room, cancellationToken);
    }
}
