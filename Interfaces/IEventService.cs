using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public record EventResult(bool Success, string? Error = null, int EventId = 0);

public interface IEventService
{
    Task<DashboardViewModel> GetDashboardAsync(int organizationId);
    Task<List<Event>> GetMyEventsAsync(int organizationId);
    Task<Event?> GetByIdAsync(int id, int organizationId);
    Task<EventFormViewModel?> GetForEditAsync(int id, int organizationId);
    Task<EventResult> CreateAsync(int organizationId, EventFormViewModel model);
    Task<EventResult> UpdateAsync(int organizationId, EventFormViewModel model);
}