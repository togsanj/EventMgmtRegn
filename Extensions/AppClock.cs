namespace EventMgmtRegn.Extensions;

public static class AppClock
{
    // India Standard Time = UTC + 5:30
    private static readonly TimeSpan Offset = TimeSpan.FromMinutes(330);

    public static DateTime Now => DateTime.UtcNow + Offset;

    public static DateTime ToIst(DateTime utc) => utc + Offset;
}