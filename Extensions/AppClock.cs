namespace EventMgmtRegn.Extensions;

public static class AppClock
{
    // India Standard Time = UTC + 5:30
    private static readonly TimeSpan Offset = TimeSpan.FromMinutes(330);

    public static DateTime Now => DateTime.UtcNow + Offset;

    /// Database me UTC time rehta hai, dikhane ke liye IST.
    public static DateTime FromUtc(DateTime utc) => utc + Offset;


}