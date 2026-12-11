using EventMgmtRegn.Models;

namespace EventMgmtRegn.Interfaces;

public interface IAdminRepository
{
    Task<AdminAccount?> GetAdminByEmailAsync(string email);

    /// > 0 naya admin, 0 admin pehle se hai, -1 email kisi organization ka hai.
    Task<int> SeedAdminAsync(string name, string email, string phone, string passwordHash);

    Task<PlatformStats> GetStatsAsync();

    Task<int> CountOrganizationsAsync(AdminOrgQuery query);
    Task<List<OrganizationRow>> SearchOrganizationsAsync(AdminOrgQuery query);
    Task<bool> SetOrganizationActiveAsync(int id, bool active);

    Task<int> CountEventsAsync(AdminEventQuery query);
    Task<List<AdminEventRow>> SearchEventsAsync(AdminEventQuery query);
    Task<AdminEventRow?> GetEventAsync(int id);
    Task<bool> TakedownEventAsync(int id, string reason);
    Task<bool> RestoreEventAsync(int id);
}