using EventMgmtRegn.Models;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public interface ILandingPageService
{
    Task<LandingEditorViewModel?> GetEditorAsync(int eventId, int organizationId);
    Task<LandingPageViewModel?> GetPreviewAsync(int eventId, int organizationId);
    Task<ServiceResult> SaveSettingsAsync(int organizationId, LandingSettingsViewModel model);

    Task<ServiceResult> AddSectionAsync(int organizationId, int eventId, string sectionType);
    Task<SectionFormViewModel?> GetSectionFormAsync(int organizationId, int eventId, int sectionId);
    Task<ServiceResult> SaveSectionAsync(int organizationId, SectionFormViewModel model);
    Task<ServiceResult> MoveSectionAsync(int organizationId, int eventId, int sectionId, bool up);
    Task<ServiceResult> ToggleSectionAsync(int organizationId, int eventId, int sectionId);
    Task<ServiceResult> DeleteSectionAsync(int organizationId, int eventId, int sectionId);

    Task PrepareForPublishAsync(int organizationId, int eventId);
}