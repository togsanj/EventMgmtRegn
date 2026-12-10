namespace EventMgmtRegn.Models.Entities;

/// Ek field ka jawab. JSON me jaakar SQL ke RegistrationAnswers me jaata hai.
public record RegistrationAnswer(int FormFieldId, string FieldLabel, string? Value);

public class NewRegistration
{
    public int EventId { get; set; }
    public int TicketCategoryId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public List<RegistrationAnswer> Answers { get; set; } = new();
}