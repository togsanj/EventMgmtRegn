using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;
using EventMgmtRegn.Models.Entities;

namespace EventMgmtRegn.Services;

public class FormSubmission
{
    public Dictionary<int, string[]> Values { get; } = new();   // galti par form dobara bharne ke liye
    public Dictionary<int, string> Errors { get; } = new();
    public List<RegistrationAnswer> Answers { get; } = new();

    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }

    public bool IsValid => Errors.Count == 0;
}

public static class FormSubmissionValidator
{
    private static readonly Regex PhoneRegex = new(@"\A[6-9][0-9]{9}\z", RegexOptions.Compiled);

    // abc@xyz.com chalega. abc@xyz (bina .com wale) aur do @ wale nahi chalenge.
    private static readonly Regex EmailRegex =
        new(@"\A[^@\s]+@[^@\s.]+(\.[^@\s.]+)+\z", RegexOptions.Compiled);

    public static FormSubmission Validate(IEnumerable<FormField> fields, IFormCollection form)
    {
        var result = new FormSubmission();

        foreach (var f in fields)
        {
            var values = form[$"f_{f.Id}"]
                .Select(v => (v ?? string.Empty).Trim())
                .Where(v => v.Length > 0)
                .ToArray();
            result.Values[f.Id] = values;

            // Sirf checkbox me ek se zyada value ho sakti hai
            if (f.FieldType != "checkbox" && values.Length > 1)
            {
                result.Errors[f.Id] = "Invalid value.";
                continue;
            }

            if (values.Length == 0)
            {
                if (f.IsRequired) result.Errors[f.Id] = $"{f.Label} is required.";
                continue;   // optional aur khaali, aage kuch check nahi
            }

            var error = CheckValues(f, values);
            if (error != null)
            {
                result.Errors[f.Id] = error;
                continue;
            }

            var stored = f.FieldType == "checkbox" ? string.Join(", ", values) : values[0];

            // Full Name, Email, Phone Registrations ke columns me, baaki RegistrationAnswers me
            switch (f.SystemKey)
            {
                case "FullName": result.FullName = stored; break;
                case "Email": result.Email = stored.ToLowerInvariant(); break;
                case "Phone": result.Phone = stored; break;
                default: result.Answers.Add(new RegistrationAnswer(f.Id, f.Label, stored)); break;
            }
        }

        return result;
    }

    private static string? CheckValues(FormField f, string[] values)
    {
        var v = values[0];

        switch (f.FieldType)
        {
            //case "email":
            //    return v.Length <= 200 && new EmailAddressAttribute().IsValid(v)
            //        ? null : "Enter a valid email address.";

            case "email":
                return v.Length <= 200 && EmailRegex.IsMatch(v)
                    ? null : "Enter a valid email address.";

            case "phone":
                return PhoneRegex.IsMatch(v) ? null : "Enter a valid 10-digit mobile number.";



            case "number":
                if (!decimal.TryParse(v, NumberStyles.Number, CultureInfo.InvariantCulture, out var n))
                    return "Enter a valid number.";
                if (f.MinValue is { } min && n < min) return $"Must be at least {min:0.##}.";
                if (f.MaxValue is { } max && n > max) return $"Must be at most {max:0.##}.";
                return null;

            case "date":
                return DateTime.TryParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out _) ? null : "Enter a valid date.";

            case "dropdown":
            case "radio":
                return f.Options.Contains(v) ? null : "Choose one of the listed options.";

            case "checkbox":
                return values.All(o => f.Options.Contains(o)) ? null : "Choose only from the listed options.";

            default:   // text, textarea
                var maxLen = f.MaxLength ?? (f.FieldType == "textarea" ? 5000 : 500);
                var minLen = f.MinLength ?? 0;
                if (f.SystemKey == "FullName")
                {
                    minLen = Math.Max(minLen, 2);
                    maxLen = Math.Min(maxLen, 150);
                }
                if (v.Length < minLen) return $"Enter at least {minLen} characters.";
                if (v.Length > maxLen) return $"Enter at most {maxLen} characters.";
                return null;
        }
    }
}