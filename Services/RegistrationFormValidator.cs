using System.Globalization;
using System.Text.RegularExpressions;
using EventMgmtRegn.Models.Entities;

namespace EventMgmtRegn.Services;

public static class RegistrationFormValidator
{
    private static readonly Regex EmailRx = new(@"\A[^@\s]+@[^@\s]+\.[^@\s]+\z");
    private static readonly Regex PhoneRx = new(@"\A[6-9][0-9]{9}\z");

    /// Error message deta hai, sab theek ho to null.
    public static string? Check(FormField f, string[] values)
    {
        var label = f.Label;
        if (values.Length == 0)
            return f.IsRequired ? $"{label} is required." : null;

        if (f.FieldType == "checkbox")
            return values.All(f.Options.Contains) ? null : $"Choose valid options for {label}.";

        if (values.Length > 1) return $"Only one value is allowed for {label}.";
        var v = values[0];

        switch (f.FieldType)
        {
            case "email":
                return v.Length <= 200 && EmailRx.IsMatch(v) ? null : "Enter a valid email address.";

            case "phone":
                return PhoneRx.IsMatch(v) ? null : "Enter a valid 10-digit mobile number.";

            case "number":
                if (!decimal.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var n))
                    return $"{label} must be a number.";
                if (f.MinValue is { } min && n < min) return $"{label} must be at least {min:0.##}.";
                if (f.MaxValue is { } max && n > max) return $"{label} must be at most {max:0.##}.";
                return null;

            case "date":
                return DateTime.TryParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)
                    ? null : $"Enter a valid date for {label}.";

            case "dropdown":
            case "radio":
                return f.Options.Contains(v) ? null : $"Choose a valid option for {label}.";

            default:   // text, textarea
                var limit = f.SystemKey == "FullName" ? 150 : f.FieldType == "textarea" ? 5000 : 500;
                var maxLength = Math.Min(f.MaxLength ?? limit, limit);
                if (f.MinLength is { } minLength && v.Length < minLength)
                    return $"{label} must be at least {minLength} characters.";
                return v.Length > maxLength ? $"{label} can be at most {maxLength} characters." : null;
        }
    }
}