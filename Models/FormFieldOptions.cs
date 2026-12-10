namespace EventMgmtRegn.Models;

public record FieldTypeInfo(string Key, string DisplayName,
    bool IsChoice = false, bool IsText = false, bool IsNumber = false);

public record FieldPreset(string Key, string Label, string FieldType, string? SystemKey = null,
    string[]? Options = null, int? MinValue = null, int? MaxValue = null, bool IsRequired = false);

public static class FormFieldOptions
{
    public static readonly FieldTypeInfo[] Types =
    {
        new("text",     "Short text",        IsText: true),
        new("textarea", "Long text",         IsText: true),
        new("email",    "Email"),
        new("phone",    "Phone"),
        new("number",   "Number",            IsNumber: true),
        new("dropdown", "Dropdown",          IsChoice: true),
        new("radio",    "Radio buttons",     IsChoice: true),
        new("checkbox", "Checkboxes",        IsChoice: true),
        new("date",     "Date")
    };

    // Letter me jo fields likhe hain, ek click me judne wale
    public static readonly FieldPreset[] Presets =
    {
        new("phone",       "Phone",              "phone", SystemKey: "Phone", IsRequired: true),
        new("college",     "College / University","text"),
        new("course",      "Course / Branch",    "text"),
        new("year",        "Year of study",      "dropdown",
            Options: new[] { "1st year", "2nd year", "3rd year", "4th year", "Passed out" }),
        new("company",     "Company",            "text"),
        new("designation", "Designation",        "text"),
        new("age",         "Age",                "number", MinValue: 1, MaxValue: 120),
        new("gender",      "Gender",             "radio",
            Options: new[] { "Male", "Female", "Other", "Prefer not to say" }),
        new("address",     "Address",            "textarea")
    };

    public static FieldTypeInfo? FindType(string? key) => Types.FirstOrDefault(t => t.Key == key);
    public static FieldPreset? FindPreset(string? key) => Presets.FirstOrDefault(p => p.Key == key);

    /// Textarea ki har line ek option, khaali lines aur duplicate hata do.
    public static List<string> ParseOptions(string? text) =>
        (text ?? string.Empty)
            .Split('\n')
            .Select(o => o.Trim())
            .Where(o => o.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(30)
            .ToList();
}