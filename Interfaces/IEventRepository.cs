using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public interface IEventRepository
{
    Task<int> CreateAsync(Event ev);                          // naya Id, ya -1 agar slug repeat ho
    Task<bool> UpdateAsync(Event ev);                         // false agar event is org ka nahi
    Task<Event?> GetByIdAsync(int id, int organizationId);
    Task<List<Event>> GetByOrganizationAsync(int organizationId);
    Task<List<Event>> GetUpcomingAsync(int organizationId, int top);
    Task<List<Event>> GetPastAsync(int organizationId, int top);
    Task<bool> SlugExistsAsync(string slug);
    Task<DashboardStats> GetStatsAsync(int organizationId);

    Task<bool> UpdateRegistrationSettingsAsync(int eventId, int organizationId, DateTime start, DateTime end, int max);

    Task<Event?> GetPublishedBySlugAsync(string slug);
    Task<bool> SetStatusAsync(int eventId, int organizationId, string status);
    Task<bool> SetRegistrationClosedAsync(int eventId, int organizationId, bool closed);

    Task<bool> DeleteAsync(int eventId, int organizationId);
}