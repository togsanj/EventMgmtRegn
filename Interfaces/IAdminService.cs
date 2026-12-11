using EventMgmtRegn.Models;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public record AdminLoginResult(bool Success, string? Error = null, int Id = 0, string Name = "", string Email = "");

public interface IAdminService
{
    Task<AdminLoginResult> LoginAsync(string email, string password);
    Task EnsureSeedAdminAsync(string? email, string? password);

    Task<AdminDashboardViewModel> GetDashboardAsync();
    Task<OrganizationsPageViewModel> SearchOrganizationsAsync(OrgFilter filter);
    Task<ServiceResult> SetOrganizationActiveAsync(int organizationId, bool active);

    Task<AdminEventsPageViewModel> SearchEventsAsync(AdminEventFilter filter);
    Task<TakedownFormViewModel?> GetTakedownFormAsync(int eventId);
    Task<ServiceResult> TakedownAsync(TakedownFormViewModel model);
    Task<ServiceResult> RestoreAsync(int eventId);
}