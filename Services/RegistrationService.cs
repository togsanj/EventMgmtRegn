using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Services;

public class RegistrationService : IRegistrationService
{
    private static readonly Regex CodeFormat = new(@"\AREG-[A-Z0-9]{6}\z", RegexOptions.Compiled);

    // Email ke HTML me <img src="cid:..."> isi id se jodi image dikhaata hai
    private const string QrContentId = "ticket-qr@eventmgmtregn.local";

    private readonly IPublicEventService _public;
    private readonly IRegistrationRepository _registrations;
    private readonly IEmailService _email;
    private readonly IQrCodeService _qr;

    public RegistrationService(IPublicEventService publicEvents, IRegistrationRepository registrations,
                               IEmailService email, IQrCodeService qr)
    {
        _public = publicEvents;
        _registrations = registrations;
        _email = email;
        _qr = qr;
    }

    public async Task<RegistrationOutcome> RegisterAsync(string slug, int ticketCategoryId,
        IFormCollection form, string baseUrl)
    {
        var page = await _public.GetPageAsync(slug);
        if (page is null) return new RegistrationOutcome(false, NotFound: true);

        // Form ke jawab check karo, aur galti par dobara dikhane ke liye page me rakh do
        var submission = FormSubmissionValidator.Validate(page.FormFields, form);
        page.FormValues = submission.Values;
        page.FormErrors = submission.Errors;
        page.SelectedTicketId = ticketCategoryId == 0 ? null : ticketCategoryId;

        // 1) Registration khuli hai?
        if (!page.Availability.IsOpen)
        {
            page.SubmitError = page.Availability.Message;
            return new RegistrationOutcome(false, Page: page);
        }

        // 2) Ticket sahi hai aur seat hai?
        var ticket = page.Categories.FirstOrDefault(c => c.Id == ticketCategoryId);
        if (ticket is null)
            page.SubmitError = "Choose a ticket category.";
        else if (RegistrationRules.SeatsFor(page.Event, ticket) <= 0)
            page.SubmitError = "This ticket category is sold out.";

        if (!submission.IsValid || page.SubmitError != null
            || string.IsNullOrWhiteSpace(submission.FullName) || string.IsNullOrWhiteSpace(submission.Email))
        {
            page.SubmitError ??= "Please correct the highlighted fields.";
            return new RegistrationOutcome(false, Page: page);
        }

        // 3) Save. Asli faisla SQL transaction karta hai (upar ki checking sirf jaldi message ke liye).
        var id = 0;
        var code = string.Empty;
        for (var attempt = 0; attempt < 5; attempt++)
        {
            code = NewCode();
            id = await _registrations.CreateAsync(new NewRegistration
            {
                EventId = page.Event.Id,
                TicketCategoryId = ticketCategoryId,
                Code = code,
                FullName = submission.FullName,
                Email = submission.Email,
                Phone = submission.Phone,
                Answers = submission.Answers
            });
            if (id != -6) break;   // -6: code ki takkar, naya code banao
        }

        if (id <= 0) return await FailFromSqlAsync(slug, page, id);

        // 4) Confirmation email (QR ke saath). Fail ho to bhi registration safe hai.
        var emailSent = false;
        var receipt = await _registrations.GetByCodeAsync(code);
        if (receipt != null)
        {
            var ticketUrl = TicketUrl(baseUrl, receipt);
            var qr = _qr.GeneratePng(ticketUrl);

            emailSent = await _email.SendAsync(receipt.Email, receipt.FullName,
                $"Registration confirmed: {receipt.EventName}",
                BuildEmail(receipt, ticketUrl),
                new EmailInlineImage(QrContentId, qr, "image/png"));
        }

        return new RegistrationOutcome(true, code, emailSent);
    }

    public async Task<RegistrationReceipt?> GetReceiptAsync(string slug, string code)
    {
        code = (code ?? string.Empty).Trim().ToUpperInvariant();
        if (!CodeFormat.IsMatch(code)) return null;

        var receipt = await _registrations.GetByCodeAsync(code);

        // Code kisi aur event ka ho to bhi nahi dikhana
        return receipt != null && string.Equals(receipt.Slug, slug, StringComparison.OrdinalIgnoreCase)
            ? receipt : null;
    }

    // Ticket ka QR (PNG). QR me ticket page ka link hai.
    public async Task<byte[]?> GetTicketQrAsync(string slug, string code, string baseUrl)
    {
        var receipt = await GetReceiptAsync(slug, code);
        return receipt is null ? null : _qr.GeneratePng(TicketUrl(baseUrl, receipt));
    }

    private static string TicketUrl(string baseUrl, RegistrationReceipt r) =>
        $"{baseUrl}/event/{r.Slug}/registered/{r.RegistrationCode}";

    // SQL ne mana kiya (kisi aur ne usi pal seat le li, ya registration band ho gayi)
    private async Task<RegistrationOutcome> FailFromSqlAsync(string slug, LandingPageViewModel stale, int code)
    {
        var page = await _public.GetPageAsync(slug);   // taaza seats dikhane ke liye
        if (page is null) return new RegistrationOutcome(false, NotFound: true);

        page.FormValues = stale.FormValues;
        page.FormErrors = stale.FormErrors;
        page.SelectedTicketId = stale.SelectedTicketId;

        switch (code)
        {
            case -2:
                page.SubmitError = "Sorry, the event has just sold out.";
                break;
            case -3:
                page.SubmitError = "Sorry, this ticket category has just sold out. Please choose another ticket.";
                break;
            case -4:
                var emailField = page.FormFields.FirstOrDefault(f => f.SystemKey == "Email");
                if (emailField != null)
                    page.FormErrors[emailField.Id] = "This email is already registered for this event.";
                page.SubmitError = "You have already registered with this email.";
                break;
            case -5:
                page.SubmitError = "Choose a valid ticket category.";
                break;
            default:
                page.SubmitError = "Registration is not open right now.";
                break;
        }

        return new RegistrationOutcome(false, Page: page);
    }

    // REG-8K3M2Q: 10 akshar (column CHAR(10)). I, L, O, 0, 1 nahi, padhne me confuse karte hain.
    private static string NewCode()
    {
        const string alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
        var chars = new char[6];
        for (var i = 0; i < chars.Length; i++)
            chars[i] = alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)];
        return "REG-" + new string(chars);
    }

    // Email me user ka diya text HTML-encode hota hai, warna koi HTML daal sakta hai
    private static string BuildEmail(RegistrationReceipt r, string ticketUrl)
    {
        static string E(string? s) => WebUtility.HtmlEncode(s ?? string.Empty);

        var start = DateTime.Today.Add(r.StartTime).ToString("hh:mm tt");
        var end = DateTime.Today.Add(r.EndTime).ToString("hh:mm tt");

        return $"""
        <div style="font-family:Arial,sans-serif;max-width:560px;margin:auto;color:#212529;">
          <h2 style="color:#4f46e5;">You are registered!</h2>
          <p>Hi {E(r.FullName)}, your registration for <strong>{E(r.EventName)}</strong> is confirmed.</p>
          <table style="border-collapse:collapse;width:100%;">
            <tr><td style="padding:6px 0;color:#6c757d;">Registration ID</td><td style="padding:6px 0;"><strong>{E(r.RegistrationCode)}</strong></td></tr>
            <tr><td style="padding:6px 0;color:#6c757d;">Ticket</td><td style="padding:6px 0;">{E(r.TicketName)}</td></tr>
            <tr><td style="padding:6px 0;color:#6c757d;">Date</td><td style="padding:6px 0;">{r.EventDate:dddd, dd MMM yyyy}, {start} - {end}</td></tr>
            <tr><td style="padding:6px 0;color:#6c757d;">{E(r.Mode)}</td><td style="padding:6px 0;">{E(r.Venue)}</td></tr>
          </table>
          <div style="text-align:center;margin:24px 0;">
            <img src="cid:{QrContentId}" alt="Ticket QR code" width="180" height="180" style="display:block;margin:0 auto 8px;" />
            <div style="color:#6c757d;font-size:13px;">Show this QR code at the entry.</div>
          </div>
          <p><a href="{E(ticketUrl)}" style="background:#4f46e5;color:#fff;padding:10px 18px;border-radius:6px;text-decoration:none;display:inline-block;">View your registration</a></p>
          <p style="color:#6c757d;font-size:13px;">Questions? Contact {E(r.OrganizerName)} at {E(r.ContactEmail)}.</p>
        </div>
        """;
    }
}