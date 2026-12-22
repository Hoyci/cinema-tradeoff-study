using Catalog.Domain.Rooms;

namespace Catalog.Application.Rooms.DTOs;

public sealed class CreateRoomDTO
{
    public required Guid TheaterId { get; set; }
    public required string Name { get; set; }
    public required RoomType Type { get; set; }
}
