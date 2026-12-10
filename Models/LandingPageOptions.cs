namespace EventMgmtRegn.Models;

public record SectionTypeInfo(string Key, string DisplayName, bool HasItems,
    string ItemTitleLabel = "", string ItemSubtitleLabel = "", string ItemTextLabel = "");

public static class LandingPageOptions
{
    public static readonly string[] Templates = { "classic", "modern" };

    public static readonly string[] Fonts =
        { "Inter", "Poppins", "Roboto", "Open Sans", "Merriweather", "Playfair Display" };

    public static readonly SectionTypeInfo[] SectionTypes =
    {
        new("About",      "About the Event",    false),
        new("Highlights", "Highlights",         true,  "Highlight",    "",                "Details"),
        new("Schedule",   "Event Schedule",     true,  "Session",      "Time",            "Description"),
        new("Speakers",   "Speakers / Guests",  true,  "Name",         "Designation",     "Short bio"),
        new("Sponsors",   "Sponsors",           true,  "Sponsor name", "Tier or website", ""),
        new("Venue",      "Venue Details",      false),
        new("FAQ",        "FAQs",               true,  "Question",     "",                "Answer"),
        new("Contact",    "Contact Information",false)
    };

    public static SectionTypeInfo? Find(string? key) => SectionTypes.FirstOrDefault(t => t.Key == key);

    public static string TemplateLabel(string t) =>
        t == "modern" ? "Modern (text and image side by side)" : "Classic (full-width banner)";

    public static string FontUrl(string font) =>
        $"https://fonts.googleapis.com/css2?family={font.Replace(' ', '+')}:wght@400;600;700&display=swap";
}