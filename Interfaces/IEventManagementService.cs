using EventMgmtRegn.Models;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public interface IEventManagementService
{
    Task<EventDashboardViewModel?> GetDashboardAsync(int eventId, int organizationId);
    Task<ServiceResult> CancelAsync(int organizationId, int eventId);
    Task<ServiceResult> DeleteAsync(int organizationId, int eventId);
}