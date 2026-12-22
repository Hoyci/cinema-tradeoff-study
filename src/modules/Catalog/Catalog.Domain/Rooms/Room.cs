using Shared.Domain.Exceptions;

namespace Catalog.Domain.Rooms;

public enum RoomType
{
    STANDARD,
    THREED,
    IMAX,
    VIP
}

public enum RoomStatus
{
    Active,
    Maintenance
}

public enum SeatType
{
    STANDARD,
    WHEELCHAIR,
    COMPANION,
    COUPLE,
    VIP
}

public class Room : Shared.Domain.Models.Entity
{
    public Guid TheaterId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public RoomType Type { get; private set; }
    public RoomStatus Status { get; private set; } = RoomStatus.Active;
    public List<RoomSeat> Seats { get; private set; } = [];
    public int Capacity => Seats.Count;

    private Room() { }

    public static Room Create(Guid theaterId, string name, RoomType type)
    {
        if (theaterId == Guid.Empty)
            throw new InvalidInputException("Theater is required.", nameof(theaterId));
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidInputException("Name is required.", nameof(name));

        return new Room
        {
            TheaterId = theaterId,
            Name = name.Trim(),
            Type = type,
            Status = RoomStatus.Active
        };
    }

    public void ConfigureSeats(IEnumerable<RoomSeat> seats)
    {
        ArgumentNullException.ThrowIfNull(seats);

        var seatList = seats.ToList();
        if (seatList.Count == 0)
            throw new InvalidInputException("Room must have at least one seat.", nameof(seats));

        var duplicates = seatList
            .GroupBy(seat => seat.Code)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();
        if (duplicates.Count > 0)
            throw new InvalidInputException($"Duplicate seats: {string.Join(", ", duplicates)}", nameof(seats));

        Seats.Clear();
        Seats.AddRange(seatList);
    }
}

public class RoomSeat
{
    public int Id { get; private set; }
    public string Row { get; private set; } = string.Empty;
    public int Number { get; private set; }
    public SeatType Type { get; private set; }
    public string Code => $"{Row}{Number}";

    private RoomSeat() { }

    public RoomSeat(string row, int number, SeatType type)
    {
        if (string.IsNullOrWhiteSpace(row))
            throw new InvalidInputException("Row is required.", nameof(row));
        if (number <= 0)
            throw new InvalidInputException("Seat number must be greater than zero.", nameof(number));

        Row = row.Trim().ToUpperInvariant();
        Number = number;
        Type = type;
    }
}
