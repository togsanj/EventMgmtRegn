using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public interface IRegistrationRepository
{
    Task<List<RecentRegistration>> GetRecentByOrganizationAsync(int organizationId, int top);

    /// > 0 naya Id. Negative: -1 khuli nahi, -2 event full, -3 ticket full, -4 email repeat, -5 galat ticket, -6 code takkar.
    Task<int> CreateAsync(NewRegistration registration);

    Task<RegistrationReceipt?> GetByCodeAsync(string code);
}