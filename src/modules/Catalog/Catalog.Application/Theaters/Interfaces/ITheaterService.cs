using Catalog.Application.Theaters.DTOs;
using Catalog.Domain.Theaters;

namespace Catalog.Application.Theaters.Interfaces;

public interface ITheaterService
{
    Task<List<Theater>> GetTheatersAsync(CancellationToken cancellationToken);
    Task<Theater> CreateTheaterAsync(CreateTheaterDTO theaterDto, CancellationToken cancellationToken);
}
