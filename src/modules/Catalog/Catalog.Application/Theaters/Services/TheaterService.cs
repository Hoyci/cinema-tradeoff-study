using Catalog.Application.Theaters.DTOs;
using Catalog.Application.Theaters.Interfaces;
using Catalog.Domain.Theaters;

namespace Catalog.Application.Theaters.Services;

public sealed class TheaterService(ITheaterRepository repository) : ITheaterService
{
    public async Task<List<TheaterResponseDTO>> GetTheatersAsync(CancellationToken cancellationToken)
    {
        var theaters = await repository.GetTheatersAsync(cancellationToken);
        return theaters.Select(TheaterResponseDTO.From).ToList();
    }

    public async Task<TheaterResponseDTO> CreateTheaterAsync(CreateTheaterDTO theaterDto, CancellationToken cancellationToken)
    {
        var theater = Theater.Create(theaterDto.Name, theaterDto.Address);
        await repository.CreateTheaterAsync(theater, cancellationToken);
        return TheaterResponseDTO.From(theater);
    }
}
