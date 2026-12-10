namespace EventMgmtRegn.Models.ViewModels;

public class RegistrationReceipt
{
    public int Id { get; set; }
    public string RegistrationCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; }   // UTC

    public int EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string Mode { get; set; } = string.Empty;
    public string? Venue { get; set; }
    public string? OrganizerName { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string TicketName { get; set; } = string.Empty;

    // Confirmation page par poora email nahi dikhate: s****@gmail.com
    public string MaskedEmail
    {
        get
        {
            var at = Email.IndexOf('@');
            if (at <= 1) return Email;
            return Email[0] + new string('*', Math.Min(at - 1, 5)) + Email[at..];
        }
    }
}