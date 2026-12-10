using EventMgmtRegn.Models;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public interface IFormBuilderService
{
    Task<FormBuilderViewModel?> GetBuilderAsync(int eventId, int organizationId);
    Task<ServiceResult> AddPresetAsync(int organizationId, int eventId, string presetKey);
    Task<FormFieldViewModel?> GetFieldFormAsync(int organizationId, int eventId, int fieldId);   // 0 = naya
    Task<ServiceResult> SaveFieldAsync(int organizationId, FormFieldViewModel model);
    Task<ServiceResult> MoveFieldAsync(int organizationId, int eventId, int fieldId, bool up);
    Task<ServiceResult> DeleteFieldAsync(int organizationId, int eventId, int fieldId);
}