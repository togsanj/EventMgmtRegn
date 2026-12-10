using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public interface IRegistrationRepository
{
    Task<List<RecentRegistration>> GetRecentByOrganizationAsync(int organizationId, int top);
    Task<int> CreateAsync(NewRegistration registration);
    Task<RegistrationDetails?> GetByCodeAsync(string slug, string code);
}