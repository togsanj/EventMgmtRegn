using System.ComponentModel.DataAnnotations;
using EventMgmtRegn.Extensions;
using EventMgmtRegn.Models.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EventMgmtRegn.Models.ViewModels;

// Appearance form
public class LandingSettingsViewModel : IValidatableObject
{
    public int EventId { get; set; }

    [Required] public string Template { get; set; } = "classic";

    [StringLength(250)]
    [Display(Name = "Page heading")]
    public string? HeadingText { get; set; }

    [StringLength(400)]
    public string? Tagline { get; set; }

    [Required, Display(Name = "Primary color")]
    public string PrimaryColor { get; set; } = "#4f46e5";

    [Required, Display(Name = "Background color")]
    public string BackgroundColor { get; set; } = "#ffffff";

    [Required, Display(Name = "Font")]
    public string FontFamily { get; set; } = "Inter";

    [Display(Name = "Hero banner image")]
    public IFormFile? HeroImage { get; set; }

    [BindNever] public string? ExistingHeroImagePath { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (!LandingPageOptions.Templates.Contains(Template))
            yield return new ValidationResult("Choose a valid template.", new[] { nameof(Template) });
        if (!ColorHelper.IsValidHex(PrimaryColor))
            yield return new ValidationResult("Primary color must look like #4f46e5.", new[] { nameof(PrimaryColor) });
        if (!ColorHelper.IsValidHex(BackgroundColor))
            yield return new ValidationResult("Background color must look like #ffffff.", new[] { nameof(BackgroundColor) });
        if (!LandingPageOptions.Fonts.Contains(FontFamily))
            yield return new ValidationResult("Choose a font from the list.", new[] { nameof(FontFamily) });
    }
}

// Section edit form
public class SectionFormViewModel : IValidatableObject
{
    public int EventId { get; set; }
    public int Id { get; set; }

    [Required, StringLength(200)]
    [Display(Name = "Section title")]
    public string Title { get; set; } = string.Empty;

    [StringLength(5000)]
    public string? Body { get; set; }

    [Display(Name = "Show this section on the page")]
    public bool IsVisible { get; set; } = true;

    public List<SectionItem> Items { get; set; } = new();

    [Display(Name = "Section image (optional)")]
    public IFormFile? Image { get; set; }

    // Sirf dikhane ke liye, form se kabhi nahi liye jaate
    [BindNever] public string? SectionType { get; set; }
    [BindNever] public string? ExistingImagePath { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Items.Count > 50)
            yield return new ValidationResult("A section can have at most 50 items.", new[] { nameof(Items) });

        for (var i = 0; i < Items.Count; i++)
        {
            var it = Items[i];
            var hasAny = !string.IsNullOrWhiteSpace(it.Title) || !string.IsNullOrWhiteSpace(it.Subtitle)
                         || !string.IsNullOrWhiteSpace(it.Text);
            if (hasAny && string.IsNullOrWhiteSpace(it.Title))
                yield return new ValidationResult($"Item {i + 1} needs a title.", new[] { $"Items[{i}].Title" });
        }
    }
}

public class LandingEditorViewModel
{
    public Event Event { get; set; } = new();
    public LandingSettingsViewModel Settings { get; set; } = new();
    public List<PageSection> Sections { get; set; } = new();
}

// Preview aur (Step 6 me) public page, dono isi se render honge
public class LandingPageViewModel
{
    public Event Event { get; set; } = new();
    public LandingPage Page { get; set; } = new();
    public List<PageSection> Sections { get; set; } = new();
    public bool IsPreview { get; set; }

    public string Primary => ColorHelper.SafeOr(Page.PrimaryColor, "#4f46e5");
    public string Background => ColorHelper.SafeOr(Page.BackgroundColor, "#ffffff");
    public string TextColor => ColorHelper.TextOn(Background);
    public string OnPrimary => ColorHelper.TextOn(Primary);
    public string Font => LandingPageOptions.Fonts.Contains(Page.FontFamily) ? Page.FontFamily : "Inter";
    public string Template => LandingPageOptions.Templates.Contains(Page.Template) ? Page.Template : "classic";
    public string Heading => string.IsNullOrWhiteSpace(Page.HeadingText) ? Event.Name : Page.HeadingText!;
    public string? HeroImage => Page.HeroImagePath ?? Event.BannerPath;

    public List<FormField> FormFields { get; set; } = new();

    public List<TicketCategory> Categories { get; set; } = new();
    public RegistrationAvailability Availability { get; set; } = new(RegistrationState.NotConfigured, "", 0);

    // Registration galat hone par form dobara dikhane ke liye
    public Dictionary<int, string[]> FormValues { get; set; } = new();
    public Dictionary<int, string> FormErrors { get; set; } = new();
    public int? SelectedTicketId { get; set; }
    public string? SubmitError { get; set; }

}