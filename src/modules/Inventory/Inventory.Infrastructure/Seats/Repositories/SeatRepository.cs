using Inventory.Application.Seats.Interfaces;
using Inventory.Domain.Seats;
using Inventory.Infrastructure.Persistence;
using Inventory.Infrastructure.Seats.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shared.Domain.Exceptions;

namespace Inventory.Infrastructure.Seats.Repositories;

public sealed class SeatRepository(InventoryDbContext dbContext) : ISeatRepository
{
    public async Task<List<Seat>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext
            .Seats.AsNoTracking()
            .Where(seat => seat.DateDeleted == null)
            .OrderBy(seat => seat.Row)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Seat>> GetAvailableAsync(Guid roomId, Guid showtimeId, CancellationToken cancellationToken)
    {
        return await dbContext
            .Seats.AsNoTracking()
            .Where(seat => seat.DateDeleted == null
                && seat.RoomId == roomId
                && !dbContext.SeatReservations.Any(reservation =>
                    reservation.SeatId == seat.Id
                    && reservation.ShowtimeId == showtimeId
                    && reservation.DateDeleted == null))
            .OrderBy(seat => seat.Row)
            .ThenBy(seat => seat.Number)
            .ToListAsync(cancellationToken);
    }

    public async Task<Seat?> GetIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext
            .Seats.AsNoTracking()
            .FirstOrDefaultAsync(
                seat => seat.Id == id && seat.DateDeleted == null,
                cancellationToken
            );
    }

    public async Task<List<Seat>> CreateManyAsync(
        List<Seat> seats,
        CancellationToken cancellationToken)
    {
        var seatList = seats.ToList();

        try
        {
            await dbContext.Seats.AddRangeAsync(seatList, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            return seatList;
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: SeatConfiguration.UniqueSeatIndex
        })
        {
            throw new ConflictException("One or more seats already exist in this room.", exception);
        }
    }

    public async Task UpdateAsync(Seat seat, CancellationToken cancellationToken)
    {
        dbContext.Seats.Update(seat);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
