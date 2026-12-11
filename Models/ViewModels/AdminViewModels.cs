using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EventMgmtRegn.Models.ViewModels;

public class OrgFilter
{
    public string? Q { get; set; }
    public string? Status { get; set; }   // active | inactive | (khaali = sab)
    public int Page { get; set; } = 1;

    public bool HasFilters => !string.IsNullOrWhiteSpace(Q) || !string.IsNullOrEmpty(Status);

    public Dictionary<string, string> ToRouteValues(int? page = null)
    {
        var d = new Dictionary<string, string>();
        if (!string.IsNullOrWhiteSpace(Q)) d["q"] = Q!;
        if (!string.IsNullOrEmpty(Status)) d["status"] = Status!;
        if (page is > 1) d["page"] = page.Value.ToString();
        return d;
    }
}

public class AdminEventFilter
{
    public string? Q { get; set; }
    public string? Status { get; set; }
    public int? OrgId { get; set; }
    public int Page { get; set; } = 1;

    public bool HasFilters => !string.IsNullOrWhiteSpace(Q) || !string.IsNullOrEmpty(Status) || OrgId != null;

    public Dictionary<string, string> ToRouteValues(int? page = null)
    {
        var d = new Dictionary<string, string>();
        if (!string.IsNullOrWhiteSpace(Q)) d["q"] = Q!;
        if (!string.IsNullOrEmpty(Status)) d["status"] = Status!;
        if (OrgId != null) d["orgId"] = OrgId.Value.ToString();
        if (page is > 1) d["page"] = page.Value.ToString();
        return d;
    }
}

public class AdminDashboardViewModel
{
    public PlatformStats Stats { get; set; } = new();
    public List<AdminEventRow> RecentEvents { get; set; } = new();
}

public class OrganizationsPageViewModel
{
    public OrgFilter Filter { get; set; } = new();
    public List<OrganizationRow> Rows { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; } = 1;
}

public class AdminEventsPageViewModel
{
    public AdminEventFilter Filter { get; set; } = new();
    public List<AdminEventRow> Rows { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; } = 1;
}

public class TakedownFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(500, MinimumLength = 10, ErrorMessage = "Give a reason of at least 10 characters.")]
    [Display(Name = "Reason (the organizer will see this)")]
    public string Reason { get; set; } = string.Empty;

    // Sirf dikhane ke liye
    [BindNever] public string? EventName { get; set; }
    [BindNever] public string? OrganizationName { get; set; }
}