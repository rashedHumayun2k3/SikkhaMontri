namespace SikkhaMontri.BuildingBlocks.Time;

public interface IClock
{
    DateTime UtcNow { get; }
}

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}

/// <summary>Business "day" and "week" boundaries use Asia/Dhaka (UTC+6, no DST); the week runs Saturday to Friday.</summary>
public static class DhakaTime
{
    public static readonly TimeSpan Offset = TimeSpan.FromHours(6);

    public static DateOnly Today(DateTime utcNow) => DateOnly.FromDateTime(utcNow + Offset);

    /// <summary>UTC instant when the Dhaka day containing <paramref name="utcNow"/> starts.</summary>
    public static DateTime DayStartUtc(DateTime utcNow) => Today(utcNow).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) - Offset;

    /// <summary>UTC instant of the next Dhaka midnight (when daily limits reset).</summary>
    public static DateTime NextDayStartUtc(DateTime utcNow) => DayStartUtc(utcNow).AddDays(1);

    /// <summary>The Saturday that starts the Dhaka week containing <paramref name="utcNow"/>.</summary>
    public static DateOnly WeekStart(DateTime utcNow)
    {
        var today = Today(utcNow);
        var daysSinceSaturday = ((int)today.DayOfWeek + 1) % 7; // Saturday → 0, Sunday → 1 … Friday → 6
        return today.AddDays(-daysSinceSaturday);
    }
}
