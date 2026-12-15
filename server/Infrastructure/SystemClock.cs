using BusinessEsbjerg.Holiday.Service.Abstractions;

namespace BusinessEsbjerg.Holiday.Infrastructure;

public class SystemClock : IClock
{
    // The company is in Denmark, so "today" must change at midnight Danish time, not at midnight UTC.
    // The server on fly.io runs in UTC. If the time zone can't be found, we fall back to UTC.
    private static readonly TimeZoneInfo Denmark =
        TimeZoneInfo.TryFindSystemTimeZoneById("Europe/Copenhagen", out var zone) ? zone : TimeZoneInfo.Utc;

    public DateOnly Today => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Denmark));
    public DateTime UtcNow => DateTime.UtcNow;
}
