using Catalog.Domain.Movies;
using Catalog.Domain.Rooms;
using Shared.Domain.Exceptions;
using Shared.Domain.Models;

namespace Catalog.Domain.Showtimes;

public enum ShowtimeFormat
{
    TwoD,
    ThreeD,
    Imax,
    Vip
}

public enum ShowtimeLanguage
{
    Original,
    Portuguese,
    Dubbed
}

public enum ShowtimeStatus
{
    Scheduled,
    Cancelled
}

public class Showtime : Entity
{
    public Guid MovieId { get; private set; }
    public Guid RoomId { get; private set; }
    public DateTimeOffset StartsAt { get; private set; }
    public DateTimeOffset EndsAt { get; private set; }
    public ShowtimeFormat Format { get; private set; }
    public ShowtimeLanguage Language { get; private set; }
    public Money BasePrice { get; private set; } = null!;
    public ShowtimeStatus Status { get; private set; } = ShowtimeStatus.Scheduled;

    private Showtime() { }

    public static Showtime Create(
        Movie movie,
        Room room,
        DateTimeOffset startsAt,
        ShowtimeFormat format,
        ShowtimeLanguage language,
        Money basePrice)
    {
        ArgumentNullException.ThrowIfNull(movie);
        ArgumentNullException.ThrowIfNull(room);
        ArgumentNullException.ThrowIfNull(basePrice);

        if (movie.IsDeleted)
            throw new BusinessRuleException("Movie is deleted.");
        if (room.IsDeleted)
            throw new BusinessRuleException("Room is deleted.");
        if (movie.Status != MovieStatus.Active)
            throw new BusinessRuleException("Movie is not active.");
        if (room.Status != RoomStatus.Active)
            throw new BusinessRuleException("Room is not active.");
        if (room.Seats.Count == 0)
            throw new BusinessRuleException("Room has no seats configured.");

        return new Showtime
        {
            MovieId = movie.Id,
            RoomId = room.Id,
            StartsAt = startsAt,
            EndsAt = startsAt.AddMinutes(movie.DurationMinutes),
            Format = format,
            Language = language,
            BasePrice = basePrice,
            Status = ShowtimeStatus.Scheduled
        };
    }

    public void Cancel()
    {
        if (Status == ShowtimeStatus.Cancelled)
            return;

        Status = ShowtimeStatus.Cancelled;
    }
}
