namespace EventMgmtRegn.Extensions;

public static class SqlLike
{
    /// 100% ko "100 percent" ki jagah wildcard na maan le.
    public static string Escape(string s) => s.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
}