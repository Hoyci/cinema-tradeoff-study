namespace Catalog.Application.Theaters.DTOs;

public sealed class CreateTheaterDTO
{
    public required string Name { get; set; }
    public string? Address { get; set; }
}
