using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public record RegistrationOutcome(bool Success, string? Code = null, bool EmailSent = false,
    LandingPageViewModel? Page = null, bool NotFound = false);

public interface IRegistrationService
{
    Task<RegistrationOutcome> RegisterAsync(string slug, int ticketCategoryId, IFormCollection form, string baseUrl);
    Task<RegistrationReceipt?> GetReceiptAsync(string slug, string code);

    Task<byte[]?> GetTicketQrAsync(string slug, string code, string baseUrl);
}
