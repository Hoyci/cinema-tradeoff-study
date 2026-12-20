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
            .Select(index =>
            {
                var room = Room.Create(theaterId, $"Sala {index}", Types[(index - 1) % Types.Length]);
                room.ConfigureSeats(Enumerable.Range(0, 8)
                    .SelectMany(row => Enumerable.Range(1, 10)
                        .Select(number => new RoomSeat(
                            ((char)('A' + row)).ToString(),
                            number,
                            SeatFor(row, number)))));
                return room;
            })
            .ToList();
    }

    private static SeatType SeatFor(int row, int number)
    {
        if (row == 0 && number == 1)
            return SeatType.WHEELCHAIR;

        if (row == 0 && number == 2)
            return SeatType.COMPANION;

        if (row == 7)
            return SeatType.VIP;

        return SeatType.STANDARD;
    }
}
