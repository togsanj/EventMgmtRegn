namespace EventMgmtRegn.Models;

/// Participants ki search ka poora sawal. Search text pehle se LIKE-escape hokar aata hai.
public class ParticipantQuery
{
    public int EventId { get; set; }
    public int OrganizationId { get; set; }
    public string? Search { get; set; }
    public int? TicketCategoryId { get; set; }
    public DateTime? FromUtc { get; set; }
    public DateTime? ToUtc { get; set; }     // exclusive
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}