using EventMgmtRegn.Models.Entities;

namespace EventMgmtRegn.Models.ViewModels;

public class DashboardStats
{
    public int TotalEvents { get; set; }
    public int ActiveEvents { get; set; }
    public int TotalRegistrations { get; set; }
}

public class RecentRegistration
{
    public int Id { get; set; }
    public string RegistrationCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int EventId { get; set; }
    public string EventName { get; set; } = string.Empty;
    public string TicketName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class DashboardViewModel
{
    public DashboardStats Stats { get; set; } = new();
    public List<Event> Upcoming { get; set; } = new();
    public List<Event> Past { get; set; } = new();
    public List<RecentRegistration> Recent { get; set; } = new();
}