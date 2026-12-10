using System.Globalization;
using System.Text.RegularExpressions;

namespace EventMgmtRegn.Extensions;

public static class ColorHelper
{
    private static readonly Regex Hex = new(@"\A#[0-9a-fA-F]{6}\z", RegexOptions.Compiled);

    public static bool IsValidHex(string? value) => value != null && Hex.IsMatch(value);

    public static string SafeOr(string? value, string fallback) => IsValidHex(value) ? value! : fallback;

    /// Background ke upar padhne layak text color (dark ya white) chunta hai.
    public static string TextOn(string hex)
    {
        var r = int.Parse(hex.Substring(1, 2), NumberStyles.HexNumber);
        var g = int.Parse(hex.Substring(3, 2), NumberStyles.HexNumber);
        var b = int.Parse(hex.Substring(5, 2), NumberStyles.HexNumber);
        var brightness = (r * 299 + g * 587 + b * 114) / 1000.0;
        return brightness > 150 ? "#212529" : "#ffffff";
    }
}