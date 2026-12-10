using System.ComponentModel.DataAnnotations;

namespace EventMgmtRegn.Models.ViewModels;

public class EventFormViewModel : IValidatableObject
{
    public static readonly string[] Categories =
        { "Conference", "Workshop", "Seminar", "Hackathon", "Webinar", "Cultural", "Sports", "Meetup", "Other" };
    public static readonly string[] Modes = { "Offline", "Online" };

    public int Id { get; set; }

    [Required, StringLength(200, MinimumLength = 3)]
    [Display(Name = "Event Name")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(5000)]
    [DataType(DataType.MultilineText)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    [Display(Name = "Event Date")]
    public DateTime EventDate { get; set; } = DateTime.Today.AddDays(7);

    [Display(Name = "Start Time")]
    public TimeSpan StartTime { get; set; } = new(10, 0, 0);

    [Display(Name = "End Time")]
    public TimeSpan EndTime { get; set; } = new(17, 0, 0);

    [Required]
    public string Mode { get; set; } = "Offline";

    [Required, StringLength(300)]
    [Display(Name = "Venue / Meeting link")]
    public string Venue { get; set; } = string.Empty;

    [Required, StringLength(150)]
    [Display(Name = "Organizer Name")]
    public string OrganizerName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    [Display(Name = "Contact Email")]
    public string ContactEmail { get; set; } = string.Empty;

    [Required, RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit mobile number.")]
    [Display(Name = "Contact Phone")]
    public string ContactPhone { get; set; } = string.Empty;

    [Display(Name = "Event Banner")]
    public IFormFile? Banner { get; set; }

    [Display(Name = "Event Logo")]
    public IFormFile? Logo { get; set; }

    // Edit page par purani image dikhane ke liye
    public string? ExistingBannerPath { get; set; }
    public string? ExistingLogoPath { get; set; }

    // Server-side rules jo attributes se nahi ho sakte
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (EndTime <= StartTime)
            yield return new ValidationResult("End time must be after start time.", new[] { nameof(EndTime) });

        if (Id == 0 && EventDate.Date < DateTime.Today)
            yield return new ValidationResult("Event date cannot be in the past.", new[] { nameof(EventDate) });

        if (!Modes.Contains(Mode))
            yield return new ValidationResult("Choose Online or Offline.", new[] { nameof(Mode) });

        if (!Categories.Contains(Category))
            yield return new ValidationResult("Choose a valid category.", new[] { nameof(Category) });
    }
}