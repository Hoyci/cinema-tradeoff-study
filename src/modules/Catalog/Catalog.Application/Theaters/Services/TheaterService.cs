using Catalog.Application.Theaters.DTOs;
using Catalog.Application.Theaters.Interfaces;
using Catalog.Domain.Theaters;

namespace Catalog.Application.Theaters.Services;

public sealed class TheaterService(ITheaterRepository repository) : ITheaterService
{
    public async Task<List<Theater>> GetTheatersAsync(CancellationToken cancellationToken)
    {
        return await repository.GetTheatersAsync(cancellationToken);
    }

    public async Task<Theater> CreateTheaterAsync(CreateTheaterDTO theaterDto, CancellationToken cancellationToken)
    {
        var theater = Theater.Create(theaterDto.Name, theaterDto.Address);
        return await repository.CreateTheaterAsync(theater, cancellationToken);
    }
}
