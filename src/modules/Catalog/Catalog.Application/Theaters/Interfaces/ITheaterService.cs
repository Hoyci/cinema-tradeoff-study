using Catalog.Application.Theaters.DTOs;

namespace Catalog.Application.Theaters.Interfaces;

public interface ITheaterService
{
    Task<List<TheaterResponseDTO>> GetTheatersAsync(CancellationToken cancellationToken);
    Task<TheaterResponseDTO> CreateTheaterAsync(CreateTheaterDTO theaterDto, CancellationToken cancellationToken);
}
