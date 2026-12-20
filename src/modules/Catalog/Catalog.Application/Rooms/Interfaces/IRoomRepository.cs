using Catalog.Domain.Rooms;

namespace Catalog.Application.Rooms.Interfaces;

public interface IRoomRepository
{
    Task<Room?> GetRoomByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Room> CreateRoomAsync(Room room, CancellationToken cancellationToken);
    Task ConfigureSeatsAsync(Room room, CancellationToken cancellationToken);
}
