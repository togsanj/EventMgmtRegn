namespace EventMgmtRegn.Models;

public record AdminAccount(int Id, string Name, string Email, string PasswordHash, bool IsActive);

public class PlatformStats
{
    public int TotalOrganizations { get; set; }
    public int ActiveOrganizations { get; set; }
    public int TotalEvents { get; set; }
    public int PublishedEvents { get; set; }
    public int TakenDownEvents { get; set; }
    public int TotalRegistrations { get; set; }
}

public class OrganizationRow
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }   // UTC
    public int EventCount { get; set; }
    public int RegistrationCount { get; set; }
}

public class AdminEventRow
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? TakedownReason { get; set; }
    public DateTime CreatedAt { get; set; }   // UTC
    public int OrganizationId { get; set; }
    public string OrganizationName { get; set; } = string.Empty;
    public bool OrganizationIsActive { get; set; }
    public int RegistrationCount { get; set; }
}

public class AdminOrgQuery
{
    public string? Search { get; set; }   // LIKE-escape hokar
    public bool? Active { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class AdminEventQuery
{
    public string? Search { get; set; }
    public string? Status { get; set; }
    public int? OrganizationId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}