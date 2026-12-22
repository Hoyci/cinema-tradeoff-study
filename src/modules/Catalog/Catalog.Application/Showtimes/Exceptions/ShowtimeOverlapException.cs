namespace Catalog.Application.Showtimes.Exceptions;

public sealed class ShowtimeOverlapException(Exception innerException)
    : Exception("The room already has a showtime in this time range.", innerException);
