using Inventory.Domain.Seats;

namespace Inventory.Application.Seats.DTOs;

public sealed class CreateSeatsRequestDTO
{
    public required Guid RoomId { get; set; }
    public required List<SeatDTO> Seats { get; set; }
}
public sealed class SeatDTO
{
    public required string Row { get; set; }
    public required int Number { get; set; }
    public required SeatType Type { get; set; }
}

public sealed class CreatedSeatsResponseDTO
{
    public required List<CreatedSeatDTO> Data { get; set; }
}

public sealed class CreatedSeatDTO
{
    public required Guid Id { get; set; }
    public required Guid RoomId { get; set; }
    public required string Row { get; set; }
    public required int Number { get; set; }
    public required SeatType Type { get; set; }
}
