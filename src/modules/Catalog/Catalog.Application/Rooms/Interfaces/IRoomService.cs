using Catalog.Application.Rooms.DTOs;

namespace Catalog.Application.Rooms.Interfaces;

public interface IRoomService
{
    Task<RoomResponseDTO?> GetRoomByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<RoomResponseDTO> CreateRoomAsync(CreateRoomDTO roomDto, CancellationToken cancellationToken);
}
