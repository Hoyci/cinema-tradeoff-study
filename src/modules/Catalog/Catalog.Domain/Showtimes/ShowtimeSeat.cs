namespace Catalog.Domain.Showtimes;

public enum ShowtimeSeatStatus
{
    Available,
    Cancelled
}

public class ShowtimeSeat
{
    public Guid ShowtimeId { get; private set; }
    public int RoomSeatId { get; private set; }
    public ShowtimeSeatStatus Status { get; private set; } = ShowtimeSeatStatus.Available;

    private ShowtimeSeat() { }

    public static ShowtimeSeat Create(Guid showtimeId, int roomSeatId) =>
        new()
        {
            ShowtimeId = showtimeId,
            RoomSeatId = roomSeatId,
            Status = ShowtimeSeatStatus.Available
        };

    public void Cancel()
    {
        Status = ShowtimeSeatStatus.Cancelled;
    }
}
