namespace EventMgmtRegn.Models.Entities;

public class Event
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public DateTime EventDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string Mode { get; set; } = "Offline";       // Online | Offline
    public string? Venue { get; set; }
    public string? OrganizerName { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? BannerPath { get; set; }
    public string? LogoPath { get; set; }
    public string Status { get; set; } = "Draft";       // Draft | Published | Unpublished | Cancelled
    public bool RegistrationClosed { get; set; }
    public DateTime? RegStartAt { get; set; }
    public DateTime? RegEndAt { get; set; }
    public int MaxRegistrations { get; set; }
    public DateTime CreatedAt { get; set; }
    public int RegistrationCount { get; set; }          // view se aata hai

    public string? TakedownReason { get; set; }
    public bool OrganizationIsActive { get; set; } = true;
}