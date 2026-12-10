using System.Security.Cryptography;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Services;

public class RegistrationService : IRegistrationService
{
    private const string TicketKey = "ticketCategoryId";

    private readonly IPublicEventService _public;
    private readonly IRegistrationRepository _registrations;
    private readonly IEmailService _email;

    public RegistrationService(IPublicEventService publicEvents,
        IRegistrationRepository registrations, IEmailService email)
    {
        _public = publicEvents;
        _registrations = registrations;
        _email = email;
    }

    public async Task<RegisterOutcome> RegisterAsync(string slug, IFormCollection form)
    {
        var page = await _public.GetPageAsync(slug);
        if (page is null) return new RegisterOutcome();

        var input = ReadInput(page.FormFields, form);
        page.Input = input;
        if (!page.Availability.IsOpen) return new RegisterOutcome(page);

        foreach (var f in page.FormFields)
        {
            var key = $"f_{f.Id}";
            var values = input.Values.GetValueOrDefault(key) ?? Array.Empty<string>();
            var error = RegistrationFormValidator.Check(f, values);
            if (error != null) input.Errors[key] = error;
        }

        var ticket = page.Categories.FirstOrDefault(c => c.Id.ToString() == input.Value(TicketKey));
        if (ticket is null) input.Errors[TicketKey] = "Select a ticket category.";

        if (ticket is null || input.Errors.Count > 0) return new RegisterOutcome(page);

        string? System(string systemKey)
        {
            var f = page.FormFields.FirstOrDefault(x => x.SystemKey == systemKey);
            if (f is null) return null;
            var v = input.Value($"f_{f.Id}");
            return v.Length == 0 ? null : v;
        }

        var registration = new NewRegistration
        {
            EventId = page.Event.Id,
            TicketCategoryId = ticket.Id,
            FullName = System("FullName")!,
            Email = System("Email")!.ToLowerInvariant(),
            Phone = System("Phone"),
            Answers = page.FormFields
                .Where(f => f.SystemKey is null && input.Values.ContainsKey($"f_{f.Id}"))
                .Select(f => new AnswerItem(f.Id, f.Label, string.Join(", ", input.Values[$"f_{f.Id}"])))
                .ToList()
        };

        var result = 0;
        for (var attempt = 0; attempt < 5; attempt++)
        {
            registration.Code = NewCode();
            result = await _registrations.CreateAsync(registration);
            if (result != -6) break;   // -6 = code repeat, naya code banao
        }

        if (result > 0)
        {
            var details = await _registrations.GetByCodeAsync(page.Event.Slug, registration.Code);
            var sent = details != null && await _email.SendRegistrationConfirmationAsync(details);
            return new RegisterOutcome(Code: registration.Code, EmailSent: sent);
        }

        // Seats badal gayi ho sakti hain, page dobara load karo
        var fresh = await _public.GetPageAsync(slug);
        if (fresh is null) return new RegisterOutcome();

        input.GeneralError = result switch
        {
            -1 => "Registration is not open right now.",
            -2 => "Sorry, this event is full.",
            -3 => "That ticket category is no longer available.",
            -4 => "Sorry, that ticket category just sold out. Choose another one.",
            -5 => "This email is already registered for this event.",
            _ => "Registration could not be completed. Please try again."
        };
        fresh.Input = input;
        return new RegisterOutcome(fresh);
    }

    public Task<RegistrationDetails?> GetConfirmationAsync(string slug, string code) =>
        code.Length == 10
            ? _registrations.GetByCodeAsync(slug, code)
            : Task.FromResult<RegistrationDetails?>(null);

    // Sirf form ke apne fields padhte hain, baaki posted keys ignore
    private static RegistrationInput ReadInput(List<FormField> fields, IFormCollection form)
    {
        var input = new RegistrationInput();
        var keys = fields.Select(f => $"f_{f.Id}").Append(TicketKey);

        foreach (var key in keys)
        {
            var values = form[key].ToArray()
                .Select(v => (v ?? string.Empty).Replace("\r\n", "\n").Trim())
                .Where(v => v.Length > 0)
                .ToArray();
            if (values.Length > 0) input.Values[key] = values;
        }
        return input;
    }

    // Jaise EV-7KQ2M9X. 0/O aur 1/I nahi, taaki padhne me galti na ho
    private static string NewCode()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var part = new char[7];
        for (var i = 0; i < part.Length; i++)
            part[i] = chars[RandomNumberGenerator.GetInt32(chars.Length)];
        return "EV-" + new string(part);
    }
}