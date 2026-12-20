using Catalog.Domain.Rooms;

namespace Catalog.Application.Rooms.DTOs;

public sealed class CreateRoomDTO
{
    public required Guid TheaterId { get; set; }
    public required string Name { get; set; }
    public required RoomType Type { get; set; }
}

public sealed class ConfigureSeatsDTO
{
    public required List<CreateRoomSeatDTO> Seats { get; set; } = [];
}

public sealed class CreateRoomSeatDTO
{
    public required string Row { get; set; }
    public required int Number { get; set; }
    public required SeatType Type { get; set; }
}
