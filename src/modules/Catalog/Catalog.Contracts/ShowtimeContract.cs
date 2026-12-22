namespace Catalog.Contracts;

public sealed record ShowtimeContract(
    Guid Id,
    Guid MovieId,
    Guid RoomId,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    string Format,
    string Language,
    decimal BasePriceAmount,
    string Currency,
    string Status,
    bool IsCancelled);
