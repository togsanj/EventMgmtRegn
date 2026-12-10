using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models;
using EventMgmtRegn.Models.ViewModels;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace EventMgmtRegn.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> options, ILogger<EmailService> logger)
    {
        _settings = options.Value;
        _logger = logger;
    }

    public async Task<bool> SendRegistrationConfirmationAsync(RegistrationDetails d)
    {
        if (string.IsNullOrWhiteSpace(_settings.Host) || string.IsNullOrWhiteSpace(_settings.Username)
            || string.IsNullOrWhiteSpace(_settings.Password))
        {
            _logger.LogWarning("Email settings are missing, confirmation not sent for {Code}.", d.Code);
            return false;
        }

        try
        {
            var from = string.IsNullOrWhiteSpace(_settings.FromEmail) ? _settings.Username : _settings.FromEmail;

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.FromName, from));
            message.To.Add(new MailboxAddress(d.FullName, d.Email));
            message.Subject = $"Registration confirmed: {d.EventName}";
            message.Body = new TextPart("plain")
            {
                Text = $"""
                    Hi {d.FullName},

                    Your registration for {d.EventName} is confirmed.

                    Registration ID: {d.Code}
                    Ticket: {d.TicketName}
                    Date: {d.EventDate:dd MMM yyyy}, {DateTime.Today.Add(d.StartTime):hh:mm tt}
                    {(d.Mode == "Online" ? "Join link" : "Venue")}: {d.Venue}

                    Questions: {d.ContactEmail}
                    """
            };

            using var client = new MailKit.Net.Smtp.SmtpClient();
            client.Timeout = 10000;
            await client.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_settings.Username, _settings.Password);
            await client.SendAsync(new MailKit.SendRequest(message));
            await client.DisconnectAsync(true);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Confirmation email failed for {Code}.", d.Code);
            return false;
        }
    }
}