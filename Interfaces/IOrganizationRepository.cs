using EventMgmtRegn.Models.Entities;

namespace EventMgmtRegn.Interfaces;

public interface IOrganizationRepository
{
    Task<Organization?> GetByIdAsync(int id);
    Task<Organization?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);

    /// Naya Id deta hai, ya -1 agar email pehle se hai.
    Task<int> CreateAsync(Organization organization);
}