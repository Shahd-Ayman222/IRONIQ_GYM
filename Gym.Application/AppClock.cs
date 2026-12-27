namespace Gym.Application;

// The gym is in Egypt; the hosting server's clock may be in another time zone.
public static class AppClock
{
    private static readonly TimeZoneInfo Cairo = TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo");

    public static DateTime Now => ToLocal(DateTime.UtcNow);
    public static DateTime Today => Now.Date;

    public static DateTime ToLocal(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Cairo);

    public static DateTime ToUtc(DateTime local)
    {
        local = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
        // The hour skipped when summer time starts does not exist.
        if (Cairo.IsInvalidTime(local)) local = local.AddHours(1);
        return TimeZoneInfo.ConvertTimeToUtc(local, Cairo);
    }
}
