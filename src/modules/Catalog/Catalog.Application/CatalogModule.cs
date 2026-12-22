using Catalog.Application.Rooms.Interfaces;
using Catalog.Application.Showtimes.Interfaces;
using Catalog.Contracts;
using Catalog.Domain.Showtimes;

namespace Catalog.Application;

public sealed class CatalogModule(IRoomService roomService, IShowtimeService showtimeService) : ICatalogModule
{
    public async Task<bool> RoomExistsAsync(Guid roomId, CancellationToken cancellationToken)
    {
        return await roomService.GetRoomByIdAsync(roomId, cancellationToken) is not null;
    }

    public async Task<ShowtimeContract?> GetShowtimeAsync(Guid showtimeId, CancellationToken cancellationToken)
    {
        var showtime = await showtimeService.GetShowtimeByIdAsync(showtimeId, cancellationToken);
        return showtime is null ? null : new ShowtimeContract(
            showtime.Id,
            showtime.MovieId,
            showtime.RoomId,
            showtime.StartsAt,
            showtime.EndsAt,
            showtime.Format.ToString(),
            showtime.Language.ToString(),
            showtime.BasePriceAmount,
            showtime.Currency,
            showtime.Status.ToString(),
            showtime.Status == ShowtimeStatus.Cancelled);
    }
}
