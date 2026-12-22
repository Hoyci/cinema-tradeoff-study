using Catalog.Application.Rooms.DTOs;
using Catalog.Application.Rooms.Interfaces;
using Catalog.Application.Theaters.Interfaces;
using Catalog.Domain.Rooms;
using Catalog.Domain.Theaters;
using Shared.Domain.Exceptions;

namespace Catalog.Application.Rooms.Services;

public sealed class RoomService(
    IRoomRepository repository,
    ITheaterRepository theaterRepository) : IRoomService
{
    public async Task<RoomResponseDTO?> GetRoomByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var room = await repository.GetRoomByIdAsync(id, cancellationToken);
        return room is null ? null : RoomResponseDTO.From(room);
    }

    public async Task<RoomResponseDTO> CreateRoomAsync(CreateRoomDTO roomDto, CancellationToken cancellationToken)
    {
        var theater = await theaterRepository.GetTheaterByIdAsync(roomDto.TheaterId, cancellationToken)
            ?? throw new NotFoundException(nameof(Theater), roomDto.TheaterId);

        var room = Room.Create(theater.Id, roomDto.Name, roomDto.Type);
        await repository.CreateRoomAsync(room, cancellationToken);
        return RoomResponseDTO.From(room);
    }
}
