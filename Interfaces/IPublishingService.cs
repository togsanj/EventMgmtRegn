using EventMgmtRegn.Models;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public interface IPublishingService
{
    Task<PublishPanelViewModel?> GetPanelAsync(int eventId, int organizationId);
    Task<ServiceResult> PublishAsync(int organizationId, int eventId);
    Task<ServiceResult> UnpublishAsync(int organizationId, int eventId);
    Task<ServiceResult> SetRegistrationClosedAsync(int organizationId, int eventId, bool closed);
}