namespace Catalog.Domain.Showtimes;

/// <summary>Fuso usado para saber a que dia uma sessão pertence. Fixo enquanto todos os cinemas usam o mesmo.</summary>
public static class CinemaTimeZone
{
    private static readonly TimeZoneInfo TimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    /// <summary>Instante, em UTC, em que o dia começa no cinema.</summary>
    public static DateTimeOffset StartOfDay(DateOnly date)
    {
        var midnight = date.ToDateTime(TimeOnly.MinValue);
        return new DateTimeOffset(midnight, TimeZone.GetUtcOffset(midnight)).ToUniversalTime();
    }
}
