using Shared.Domain.Exceptions;
using Shared.Domain.Models;

namespace Inventory.Domain.Seats;

public class Seat : Entity
{
    public Guid RoomId { get; private set; }
    public string Row { get; private set; } = string.Empty;
    public int Number { get; private set; }
    public SeatType Type { get; private set; }

    private Seat() {}
    
    public static Seat Create(
        Guid roomId,
        string row,
        int number,
        SeatType type
    )
    {
        if (roomId == Guid.Empty)
            throw new InvalidInputException("Room is required.", nameof(roomId));
        if (string.IsNullOrWhiteSpace(row))
            throw new InvalidInputException("Row is required.", nameof(row));
        if (number <= 0)
            throw new InvalidInputException("Seat number must be greater than zero.", nameof(number));
        if (!Enum.IsDefined(type))
            throw new InvalidInputException("Seat type is invalid.", nameof(type));

        return new Seat
        {
            RoomId = roomId,
            Row = row.Trim().ToUpperInvariant(),
            Number = number,
            Type = type
        };
    }
}

public enum SeatType
{
    STANDARD,
    COUPLE,
    VIP,
    WHEELCHAIR,
    COMPANION
}