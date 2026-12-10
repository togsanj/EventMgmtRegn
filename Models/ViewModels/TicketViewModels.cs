using System.ComponentModel.DataAnnotations;
using EventMgmtRegn.Models.Entities;

namespace EventMgmtRegn.Models.ViewModels;

public class TicketCategoryViewModel
{
    public int EventId { get; set; }
    public int Id { get; set; }   // 0 matlab naya

    [Required, StringLength(100, MinimumLength = 2)]
    [Display(Name = "Category name")]
    public string Name { get; set; } = string.Empty;

    [Required, Range(1, 100000, ErrorMessage = "Quantity must be between 1 and 100000.")]
    [Display(Name = "Number of seats")]
    public int? Quantity { get; set; }
}

public class RegistrationSettingsViewModel : IValidatableObject
{
    public int EventId { get; set; }

    [Required, Display(Name = "Registration opens")]
    public DateTime? RegStartAt { get; set; }

    [Required, Display(Name = "Registration closes")]
    public DateTime? RegEndAt { get; set; }

    [Required, Range(1, 100000, ErrorMessage = "Maximum must be between 1 and 100000.")]
    [Display(Name = "Maximum registrations for this event")]
    public int? MaxRegistrations { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (RegStartAt is { } start && RegEndAt is { } end && end <= start)
            yield return new ValidationResult("Registration must close after it opens.", new[] { nameof(RegEndAt) });
    }
}

public class TicketsPageViewModel
{
    public Event Event { get; set; } = new();
    public List<TicketCategory> Categories { get; set; } = new();
    public RegistrationSettingsViewModel Settings { get; set; } = new();
    public RegistrationAvailability Availability { get; set; } = new(RegistrationState.NotConfigured, "", 0);
    public int EffectiveCapacity { get; set; }
    public int SeatsLeft { get; set; }
}