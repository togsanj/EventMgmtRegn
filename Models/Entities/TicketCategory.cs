namespace EventMgmtRegn.Models.Entities;

public class TicketCategory
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int SortOrder { get; set; }
    public int RegisteredCount { get; set; }   // SQL se aata hai

    public int Remaining => Math.Max(0, Quantity - RegisteredCount);
}