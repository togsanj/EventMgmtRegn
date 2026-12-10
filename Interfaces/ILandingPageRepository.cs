using EventMgmtRegn.Models.Entities;

namespace EventMgmtRegn.Interfaces;

public interface ILandingPageRepository
{
    Task<LandingPage?> GetAsync(int eventId);
    Task SaveAsync(LandingPage page);
}