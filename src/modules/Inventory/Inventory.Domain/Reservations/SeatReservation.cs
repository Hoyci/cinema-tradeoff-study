using Shared.Domain.Exceptions;
using Shared.Domain.Models;

namespace Inventory.Domain.Reservations;

public class SeatReservation : Entity
{
    public Guid ShowtimeId { get; private set; }
    public Guid SeatId { get; private set; }

    private SeatReservation() { }

    public static SeatReservation Create(Guid showtimeId, Guid seatId)
    {
        if (showtimeId == Guid.Empty)
            throw new InvalidInputException("ShowtimeId is required.", nameof(showtimeId));
        if (seatId == Guid.Empty)
            throw new InvalidInputException("Seat is required.", nameof(seatId));

        return new SeatReservation
        {
            ShowtimeId = showtimeId,
            SeatId = seatId
        };
    }
}