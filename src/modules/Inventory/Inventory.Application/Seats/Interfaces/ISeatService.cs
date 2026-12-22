using Inventory.Application.Seats.DTOs;

namespace Inventory.Application.Seats.Interfaces;

public interface ISeatService
{
    Task<CreatedSeatsResponseDTO> CreateManyAsync(CreateSeatsRequestDTO dto, CancellationToken cancellationToken);
}