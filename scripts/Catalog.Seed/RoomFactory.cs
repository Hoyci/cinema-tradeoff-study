using Catalog.Domain.Rooms;

namespace Catalog.Seed;

public static class RoomFactory
{
    private static readonly RoomType[] Types =
    [
        RoomType.STANDARD,
        RoomType.THREED,
        RoomType.IMAX,
        RoomType.VIP
    ];

    public static List<Room> Create(Guid theaterId, int count)
    {
        return Enumerable.Range(1, count)
            .Select(index => Room.Create(theaterId, $"Sala {index}", Types[(index - 1) % Types.Length]))
            .ToList();
    }
}
