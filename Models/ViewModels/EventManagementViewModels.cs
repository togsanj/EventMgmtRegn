using EventMgmtRegn.Models.Entities;

namespace EventMgmtRegn.Models.ViewModels;

public record DailyCount(DateTime Day, int Total);
public record ParticipantAnswer(string Label, string? Value);
public record EventAnswer(int RegistrationId, string Label, string? Value);
public record CsvExport(string FileName, byte[] Content);

public class EventDashboardViewModel
{
    public Event Event { get; set; } = new();
    public List<TicketCategory> Categories { get; set; } = new();
    public RegistrationAvailability Availability { get; set; } = new(RegistrationState.NotConfigured, "", 0);
    public int SeatsLeft { get; set; }
    public int EffectiveCapacity { get; set; }
    public List<DailyCount> Daily { get; set; } = new();   // pichle 14 din
    public int DailyMax => Daily.Count == 0 ? 0 : Daily.Max(d => d.Total);
}

public class ParticipantRow
{
    public int Id { get; set; }
    public string RegistrationCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; }   // UTC
    public string TicketName { get; set; } = string.Empty;
}

public class ParticipantFilter
{
    public string? Q { get; set; }
    public int? TicketId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public int Page { get; set; } = 1;

    public bool HasFilters => !string.IsNullOrWhiteSpace(Q) || TicketId != null || From != null || To != null;

    /// Pagination aur export ke links me filters aage le jaane ke liye.
    public Dictionary<string, string> ToRouteValues(int eventId, int? page = null)
    {
        var d = new Dictionary<string, string> { ["eventId"] = eventId.ToString() };
        if (!string.IsNullOrWhiteSpace(Q)) d["q"] = Q!;
        if (TicketId != null) d["ticketId"] = TicketId.Value.ToString();
        if (From != null) d["from"] = From.Value.ToString("yyyy-MM-dd");
        if (To != null) d["to"] = To.Value.ToString("yyyy-MM-dd");
        if (page is > 1) d["page"] = page.Value.ToString();
        return d;
    }
}

public class ParticipantsPageViewModel
{
    public Event Event { get; set; } = new();
    public ParticipantFilter Filter { get; set; } = new();
    public List<TicketCategory> Categories { get; set; } = new();
    public List<ParticipantRow> Rows { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; } = 1;
}

public class ParticipantDetailViewModel
{
    public Event Event { get; set; } = new();
    public ParticipantRow Registration { get; set; } = new();
    public List<ParticipantAnswer> Answers { get; set; } = new();
}

