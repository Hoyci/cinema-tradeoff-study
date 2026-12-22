using Shared.Domain.Exceptions;

namespace Catalog.Application.Showtimes.Exceptions;

public sealed class ShowtimeOverlapException(Exception innerException)
    : ConflictException("The room already has a showtime in this time range.", innerException);
