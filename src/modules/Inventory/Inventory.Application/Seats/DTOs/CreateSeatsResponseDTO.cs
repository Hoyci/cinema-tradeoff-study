using Inventory.Domain.Seats;

namespace Inventory.Application.Seats.DTOs;

public sealed class CreateSeatsResponseDTO
{
    public required List<SeatResponseDTO> Data { get; init; }

    public static CreateSeatsResponseDTO From(IEnumerable<Seat> seats) => new()
    {
        Data = seats.Select(SeatResponseDTO.From).ToList()
    };
}
