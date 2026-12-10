using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public interface IPublicEventService
{
    /// Sirf Published event ka page, warna null.
    Task<LandingPageViewModel?> GetPageAsync(string slug);
}