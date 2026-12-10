using EventMgmtRegn.Models.Entities;

namespace EventMgmtRegn.Interfaces;

public interface IPageSectionRepository
{
    Task<List<PageSection>> GetByEventAsync(int eventId);
    Task<PageSection?> GetByIdAsync(int id, int eventId);
    Task<int> AddAsync(PageSection section);
    Task<bool> UpdateAsync(PageSection section);
    Task<bool> DeleteAsync(int id, int eventId);
    Task<bool> MoveAsync(int id, int eventId, bool up);
    Task<bool> ToggleVisibilityAsync(int id, int eventId);
}