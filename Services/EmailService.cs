using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace EventMgmtRegn.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<bool> SendAsync(string toEmail, string toName, string subject, string htmlBody,
                                      EmailInlineImage? inlineImage = null)
    {
        // Email set nahi hai to registration phir bhi chalega, bas email skip
        if (string.IsNullOrWhiteSpace(_settings.Host))
        {
            _logger.LogWarning("Email is not configured. Skipping email to {Email}.", toEmail);
            return false;
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
            message.To.Add(new MailboxAddress(toName, toEmail));
            message.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = htmlBody };
            if (inlineImage != null)
            {
                var linked = builder.LinkedResources.Add("ticket-qr.png", inlineImage.Bytes,
                    ContentType.Parse(inlineImage.MediaType));
                linked.ContentId = inlineImage.ContentId;
            }
            message.Body = builder.ToMessageBody();

            var socket = Enum.TryParse<SecureSocketOptions>(_settings.SecureSocket, true, out var parsed)
                ? parsed : SecureSocketOptions.StartTls;

            using var client = new SmtpClient { Timeout = 10000 };
            await client.ConnectAsync(_settings.Host, _settings.Port, socket);
            if (!string.IsNullOrEmpty(_settings.UserName))
                await client.AuthenticateAsync(_settings.UserName, _settings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {Email}.", toEmail);
            return false;
        }
    }
}