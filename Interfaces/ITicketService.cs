using EventMgmtRegn.Models;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public interface ITicketService
{
    Task<TicketsPageViewModel?> GetPageAsync(int eventId, int organizationId);
    Task<ServiceResult> SaveSettingsAsync(int organizationId, RegistrationSettingsViewModel model);
    Task<TicketCategoryViewModel?> GetCategoryFormAsync(int organizationId, int eventId, int categoryId);   // 0 = naya
    Task<ServiceResult> SaveCategoryAsync(int organizationId, TicketCategoryViewModel model);
    Task<ServiceResult> DeleteCategoryAsync(int organizationId, int eventId, int categoryId);
}