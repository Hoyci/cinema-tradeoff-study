using Catalog.Domain.Rooms;

namespace Catalog.Application.Rooms.DTOs;

public sealed class RoomResponseDTO
{
    public required Guid Id { get; init; }
    public required Guid TheaterId { get; init; }
    public required string Name { get; init; }
    public required RoomType Type { get; init; }
    public required RoomStatus Status { get; init; }

    public static RoomResponseDTO From(Room room) => new()
    {
        Id = room.Id,
        TheaterId = room.TheaterId,
        Name = room.Name,
        Type = room.Type,
        Status = room.Status
    };
}
