using EventMgmtRegn.Models.Entities;

namespace EventMgmtRegn.Interfaces;

public interface IFormFieldRepository
{
    Task<List<FormField>> GetByEventAsync(int eventId);
    Task SeedDefaultsAsync(int eventId);
    Task<int> AddAsync(FormField field);
    Task<bool> UpdateAsync(FormField field);
    Task<bool> DeleteAsync(int id, int eventId);
    Task<bool> MoveAsync(int id, int eventId, bool up);
}