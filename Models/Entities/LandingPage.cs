namespace EventMgmtRegn.Models.Entities;

public class LandingPage
{
    public int EventId { get; set; }
    public string Template { get; set; } = "classic";
    public string? HeadingText { get; set; }
    public string? Tagline { get; set; }
    public string PrimaryColor { get; set; } = "#4f46e5";
    public string BackgroundColor { get; set; } = "#ffffff";
    public string FontFamily { get; set; } = "Inter";
    public string? HeroImagePath { get; set; }
}