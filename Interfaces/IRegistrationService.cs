using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public interface IRegistrationService
{
    Task<RegisterOutcome> RegisterAsync(string slug, IFormCollection form);
    Task<RegistrationDetails?> GetConfirmationAsync(string slug, string code);
}