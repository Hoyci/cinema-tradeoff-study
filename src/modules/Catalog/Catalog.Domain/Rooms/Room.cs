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

public class Room : Shared.Domain.Models.Entity
{
    public Guid TheaterId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public RoomType Type { get; private set; }
    public RoomStatus Status { get; private set; } = RoomStatus.Active;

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
}
