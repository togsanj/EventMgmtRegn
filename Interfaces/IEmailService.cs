using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Interfaces;

public interface IEmailService
{
    Task<bool> SendRegistrationConfirmationAsync(RegistrationDetails details);
}