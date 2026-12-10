namespace EventMgmtRegn.Models.Entities;

public class Organization
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? LogoPath { get; set; }
    public string? Description { get; set; }
    public string Role { get; set; } = "Org";   // Org | Admin
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}