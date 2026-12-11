using EventMgmtRegn.Models;
using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public interface IRegistrationRepository
{
    Task<List<RecentRegistration>> GetRecentByOrganizationAsync(int organizationId, int top);

    /// > 0 naya Id. Negative: -1 khuli nahi, -2 event full, -3 ticket full, -4 email repeat, -5 galat ticket, -6 code takkar.
    Task<int> CreateAsync(NewRegistration registration);

    Task<RegistrationReceipt?> GetByCodeAsync(string code);

    // Participants management
    Task<int> CountAsync(ParticipantQuery query);
    Task<List<ParticipantRow>> SearchAsync(ParticipantQuery query);
    Task<ParticipantRow?> GetDetailAsync(int id, int eventId, int organizationId);
    Task<List<ParticipantAnswer>> GetAnswersAsync(int id, int eventId, int organizationId);
    Task<List<EventAnswer>> GetAnswersByEventAsync(int eventId, int organizationId);
    Task<List<DailyCount>> GetDailyCountsAsync(int eventId, int organizationId, DateTime fromUtc);
}