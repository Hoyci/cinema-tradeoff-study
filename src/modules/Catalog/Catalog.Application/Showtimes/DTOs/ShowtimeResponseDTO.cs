using Catalog.Domain.Showtimes;

namespace Catalog.Application.Showtimes.DTOs;

public sealed class ShowtimeResponseDTO
{
    public required Guid Id { get; init; }
    public required Guid MovieId { get; init; }
    public required Guid RoomId { get; init; }
    public required DateTimeOffset StartsAt { get; init; }
    public required DateTimeOffset EndsAt { get; init; }
    public required ShowtimeFormat Format { get; init; }
    public required ShowtimeLanguage Language { get; init; }
    public required decimal BasePriceAmount { get; init; }
    public required string Currency { get; init; }
    public required ShowtimeStatus Status { get; init; }

    public static ShowtimeResponseDTO From(Showtime showtime) => new()
    {
        Id = showtime.Id,
        MovieId = showtime.MovieId,
        RoomId = showtime.RoomId,
        StartsAt = showtime.StartsAt,
        EndsAt = showtime.EndsAt,
        Format = showtime.Format,
        Language = showtime.Language,
        BasePriceAmount = showtime.BasePrice.Amount,
        Currency = showtime.BasePrice.Currency,
        Status = showtime.Status
    };
}
