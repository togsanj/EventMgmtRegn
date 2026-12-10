using EventMgmtRegn.Models.Entities;

namespace EventMgmtRegn.Interfaces;

public interface ITicketCategoryRepository
{
    Task<List<TicketCategory>> GetByEventAsync(int eventId);

    /// Naya Id, ya -1 agar naam repeat ho.
    Task<int> AddAsync(TicketCategory category);

    /// 1 = ho gaya, 0 = nahi mila, -1 = naam repeat, -2 = quantity registered logon se kam.
    Task<int> UpdateAsync(TicketCategory category);

    /// 1 = delete hua, 0 = nahi mila, -2 = registrations hain.
    Task<int> DeleteAsync(int id, int eventId);
}