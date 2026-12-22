using Catalog.Domain.Theaters;

namespace Catalog.Application.Theaters.DTOs;

public sealed class TheaterResponseDTO
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string? Address { get; init; }

    public static TheaterResponseDTO From(Theater theater) => new()
    {
        Id = theater.Id,
        Name = theater.Name,
        Address = theater.Address
    };
}
