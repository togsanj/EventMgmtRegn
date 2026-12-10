using EventMgmtRegn.Models.Entities;

namespace EventMgmtRegn.Models.ViewModels;

public record ReadinessItem(string Label, bool Done, bool Required, string Url, string? Hint = null);

public class PublishPanelViewModel
{
    public Event Event { get; set; } = new();
    public List<ReadinessItem> Checklist { get; set; } = new();
    public RegistrationAvailability Availability { get; set; } = new(RegistrationState.NotConfigured, "", 0);

    public string PublicPath => $"/event/{Event.Slug}";

    // Jo items "required" hain wo sab done hon tabhi publish ho sakta hai
    public bool CanPublish => Checklist.Where(c => c.Required).All(c => c.Done);
}