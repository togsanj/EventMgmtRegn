using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public interface IParticipantService
{
    Task<ParticipantsPageViewModel?> SearchAsync(int organizationId, int eventId, ParticipantFilter filter);
    Task<ParticipantDetailViewModel?> GetDetailAsync(int organizationId, int eventId, int registrationId);
    Task<CsvExport?> ExportCsvAsync(int organizationId, int eventId, ParticipantFilter filter);
}