using Inventory.Domain.Seats;

namespace Inventory.Application.Seats.DTOs;

public sealed class SeatResponseDTO
{
    public required Guid Id { get; init; }
    public required Guid RoomId { get; init; }
    public required string Row { get; init; }
    public required int Number { get; init; }
    public required SeatType Type { get; init; }

    public static SeatResponseDTO From(Seat seat) => new()
    {
        Id = seat.Id,
        RoomId = seat.RoomId,
        Row = seat.Row,
        Number = seat.Number,
        Type = seat.Type
    };
}
