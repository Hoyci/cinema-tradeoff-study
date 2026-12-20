using Catalog.Application.Rooms.Interfaces;
using Catalog.Domain.Rooms;
using Catalog.Infrastructure.Rooms.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Rooms.Repositories;

public sealed class RoomRepository(RoomDbContext dbContext) : IRoomRepository
{
    public async Task<Room?> GetRoomByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Rooms
            .Include(room => room.Seats)
            .FirstOrDefaultAsync(room => room.Id == id && room.DateDeleted == null, cancellationToken);
    }

    public async Task<Room> CreateRoomAsync(Room room, CancellationToken cancellationToken)
    {
        dbContext.Rooms.Add(room);
        await dbContext.SaveChangesAsync(cancellationToken);
        return room;
    }

    public async Task ConfigureSeatsAsync(Room room, CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
