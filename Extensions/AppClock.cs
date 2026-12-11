namespace EventMgmtRegn.Extensions;

public static class AppClock
{
    // India Standard Time = UTC + 5:30, DST nahi hota
    private static readonly TimeSpan Offset = TimeSpan.FromMinutes(330);

    public static int OffsetMinutes => (int)Offset.TotalMinutes;

    public static DateTime Now => DateTime.UtcNow + Offset;

    /// Database me UTC rehta hai, dikhane ke liye IST.
    public static DateTime FromUtc(DateTime utc) => utc + Offset;

    /// User ne IST me date/time chuna, database UTC se compare karta hai.
    public static DateTime ToUtc(DateTime ist) => ist - Offset;
}