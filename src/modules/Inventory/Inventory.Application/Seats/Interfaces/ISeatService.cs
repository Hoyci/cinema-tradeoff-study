using Inventory.Application.Seats.DTOs;

namespace Inventory.Application.Seats.Interfaces;

public interface ISeatService
{
    Task<CreateSeatsResponseDTO> CreateManyAsync(CreateSeatsRequestDTO dto, CancellationToken cancellationToken);
    Task<List<SeatResponseDTO>> GetAvailableSeatsAsync(Guid showtimeId, CancellationToken cancellationToken);
}