using Catalog.Domain.Rooms;
using Inventory.Domain.Seats;

namespace Catalog.Seed;

public static class SeatFactory
{
    public static List<Seat> Create(IReadOnlyList<Room> rooms)
    {
        return rooms
            .SelectMany(room => Enumerable.Range(0, 8)
                .SelectMany(row => Enumerable.Range(1, 10)
                    .Select(number => Seat.Create(
                        room.Id,
                        ((char)('A' + row)).ToString(),
                        number,
                        SeatFor(row, number)))))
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
