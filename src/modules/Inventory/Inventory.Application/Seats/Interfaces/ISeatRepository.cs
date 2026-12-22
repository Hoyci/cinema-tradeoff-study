using Inventory.Domain.Seats;

namespace Inventory.Application.Seats.Interfaces;

public interface ISeatRepository
{
    Task<List<Seat>> GetAllAsync(CancellationToken cancellationToken);
    Task<Seat?> GetIdAsync(Guid id, CancellationToken cancellationToken);
    Task<List<Seat>> CreateManyAsync(List<Seat> seats, CancellationToken cancellationToken);
    Task UpdateAsync(Seat seat, CancellationToken cancellationToken);
}
