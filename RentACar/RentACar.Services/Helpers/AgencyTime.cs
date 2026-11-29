using System.Globalization;

namespace RentACar.Services.Helpers;

public static class AgencyTime
{
    private static TimeZoneInfo? _timeZone;

    private static TimeZoneInfo TimeZone => _timeZone
        ?? throw new InvalidOperationException("Agency time zone is not configured. Set Agency__TimeZone in the .env file.");

    public static void UseTimeZone(string timeZoneId)
    {
        if (string.IsNullOrWhiteSpace(timeZoneId) || !TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var timeZone))
        {
            throw new InvalidOperationException(
                "Agency time zone is missing or unknown. Set Agency__TimeZone (e.g. Europe/Sarajevo) in the .env file.");
        }

        _timeZone = timeZone;
    }

    public static DateTime AsUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };

    public static DateTime ToLocal(DateTime utc) => TimeZoneInfo.ConvertTimeFromUtc(AsUtc(utc), TimeZone);

    public static DateOnly ToLocalDate(DateTime utc) => DateOnly.FromDateTime(ToLocal(utc));

    public static DateTime StartOfDayUtc(DateOnly localDate)
        => TimeZoneInfo.ConvertTimeToUtc(localDate.ToDateTime(TimeOnly.MinValue), TimeZone);

    public static string FormatDate(DateOnly date) => date.ToString("dd.MM.yyyy.", CultureInfo.InvariantCulture);

    public static string Format(DateTime utc) => ToLocal(utc).ToString("dd.MM.yyyy. HH:mm", CultureInfo.InvariantCulture);
}
