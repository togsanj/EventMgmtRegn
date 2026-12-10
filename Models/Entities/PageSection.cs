using System.ComponentModel.DataAnnotations;

namespace EventMgmtRegn.Models.Entities;

public class SectionItem
{
    [StringLength(200)] public string? Title { get; set; }
    [StringLength(200)] public string? Subtitle { get; set; }
    [StringLength(1000)] public string? Text { get; set; }
}

public class PageSection
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string SectionType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Body { get; set; }
    public List<SectionItem> Items { get; set; } = new();   // DB me JSON, yahan list
    public string? ImagePath { get; set; }
    public int SortOrder { get; set; }
    public bool IsVisible { get; set; } = true;
}