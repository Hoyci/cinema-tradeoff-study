using Catalog.Application.Rooms.DTOs;
using Catalog.Domain.Rooms;

namespace Catalog.Application.Rooms.Interfaces;

public interface IRoomService
{
    Task<Room?> GetRoomByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Room> CreateRoomAsync(CreateRoomDTO roomDto, CancellationToken cancellationToken);
    Task ConfigureSeatsAsync(Guid roomId, ConfigureSeatsDTO dto, CancellationToken cancellationToken);
}
