namespace EventMgmtRegn.Models.Entities;

public class FormField
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string? SystemKey { get; set; }              // FullName | Email | Phone | null
    public string Label { get; set; } = string.Empty;
    public string FieldType { get; set; } = "text";
    public bool IsRequired { get; set; }
    public List<string> Options { get; set; } = new();  // DB me JSON, yahan list
    public int? MinLength { get; set; }
    public int? MaxLength { get; set; }
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public int SortOrder { get; set; }

    // Full Name aur Email badle ya hataye nahi ja sakte
    public bool IsLocked => SystemKey is "FullName" or "Email";
}