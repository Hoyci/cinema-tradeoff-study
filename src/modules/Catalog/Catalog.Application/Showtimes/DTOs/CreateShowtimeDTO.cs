using Catalog.Domain.Showtimes;

namespace Catalog.Application.Showtimes.DTOs;

public sealed class CreateShowtimeDTO
{
    public required Guid MovieId { get; set; }
    public required Guid RoomId { get; set; }
    public required DateTimeOffset StartsAt { get; set; }
    public required ShowtimeFormat Format { get; set; }
    public required ShowtimeLanguage Language { get; set; }
    public required decimal BasePriceAmount { get; set; }
    public string Currency { get; set; } = "BRL";
}
