using Catalog.Application.Rooms.Interfaces;
using Catalog.Contracts;

namespace Catalog.Application;

public sealed class CatalogModule(IRoomService roomService) : ICatalogModule
{
    public async Task<bool> RoomExistsAsync(Guid roomId, CancellationToken cancellationToken)
    {
        return await roomService.GetRoomByIdAsync(roomId, cancellationToken) is not null;
    }
}
