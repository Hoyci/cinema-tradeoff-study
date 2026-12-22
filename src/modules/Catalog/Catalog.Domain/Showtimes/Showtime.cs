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
    /// <summary>Tempo reservado para limpar a sala depois do filme.</summary>
    public static readonly TimeSpan CleaningTime = TimeSpan.FromMinutes(20);

    public Guid MovieId { get; private set; }
    public Guid RoomId { get; private set; }
    public DateTimeOffset StartsAt { get; private set; }
    /// <summary>Quando a sala fica livre: fim do filme mais <see cref="CleaningTime"/>.</summary>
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
        Money basePrice,
        TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(movie);
        ArgumentNullException.ThrowIfNull(room);
        ArgumentNullException.ThrowIfNull(basePrice);
        ArgumentNullException.ThrowIfNull(timeProvider);

        if (startsAt <= timeProvider.GetUtcNow())
            throw new InvalidInputException("Showtime must start in the future.", nameof(startsAt));

        if (movie.IsDeleted)
            throw new BusinessRuleException("Movie is deleted.");
        if (room.IsDeleted)
            throw new BusinessRuleException("Room is deleted.");
        if (movie.Status != MovieStatus.Active)
            throw new BusinessRuleException("Movie is not active.");
        if (room.Status != RoomStatus.Active)
            throw new BusinessRuleException("Room is not active.");

        // O PostgreSQL (timestamptz) só aceita gravar DateTimeOffset em UTC.
        var startsAtUtc = startsAt.ToUniversalTime();

        return new Showtime
        {
            MovieId = movie.Id,
            RoomId = room.Id,
            StartsAt = startsAtUtc,
            EndsAt = startsAtUtc.AddMinutes(movie.DurationMinutes).Add(CleaningTime),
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
