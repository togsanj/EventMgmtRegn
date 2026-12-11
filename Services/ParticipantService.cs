using System.Globalization;
using System.Text;
using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models;
using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;

namespace EventMgmtRegn.Services;

public class ParticipantService : IParticipantService
{
    private const int PageSize = 20;
    private const int MaxExportRows = 50000;

    private readonly IEventRepository _events;
    private readonly ITicketCategoryRepository _tickets;
    private readonly IRegistrationRepository _registrations;
    private readonly IFormFieldRepository _formFields;

    public ParticipantService(IEventRepository events, ITicketCategoryRepository tickets,
                              IRegistrationRepository registrations, IFormFieldRepository formFields)
    {
        _events = events;
        _tickets = tickets;
        _registrations = registrations;
        _formFields = formFields;
    }

    // ---------- List ----------

    public async Task<ParticipantsPageViewModel?> SearchAsync(int organizationId, int eventId, ParticipantFilter filter)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return null;

        var categories = await _tickets.GetByEventAsync(eventId);
        var clean = Normalize(filter, categories);
        var query = ToQuery(clean, eventId, organizationId, PageSize);

        var total = await _registrations.CountAsync(query);
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
        clean.Page = Math.Clamp(clean.Page, 1, totalPages);   // galat page number par bhi sahi page
        query.Page = clean.Page;

        var rows = total == 0 ? new List<ParticipantRow>() : await _registrations.SearchAsync(query);

        return new ParticipantsPageViewModel
        {
            Event = ev,
            Filter = clean,
            Categories = categories,
            Rows = rows,
            TotalCount = total,
            PageSize = PageSize,
            TotalPages = totalPages
        };
    }

    // ---------- Details ----------

    public async Task<ParticipantDetailViewModel?> GetDetailAsync(int organizationId, int eventId, int registrationId)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return null;

        var row = await _registrations.GetDetailAsync(registrationId, eventId, organizationId);
        if (row is null) return null;

        return new ParticipantDetailViewModel
        {
            Event = ev,
            Registration = row,
            Answers = await _registrations.GetAnswersAsync(registrationId, eventId, organizationId)
        };
    }

    // ---------- CSV ----------

    public async Task<CsvExport?> ExportCsvAsync(int organizationId, int eventId, ParticipantFilter filter)
    {
        var ev = await _events.GetByIdAsync(eventId, organizationId);
        if (ev is null) return null;

        var categories = await _tickets.GetByEventAsync(eventId);
        var query = ToQuery(Normalize(filter, categories), eventId, organizationId, MaxExportRows);
        query.Page = 1;

        var rows = await _registrations.SearchAsync(query);

        // Registration ke hisaab se uske jawab: { label -> value }
        var ids = rows.Select(r => r.Id).ToHashSet();
        var answersByRegistration = (await _registrations.GetAnswersByEventAsync(eventId, organizationId))
            .Where(a => ids.Contains(a.RegistrationId))
            .GroupBy(a => a.RegistrationId)
            .ToDictionary(g => g.Key, g => g.GroupBy(a => a.Label).ToDictionary(x => x.Key, x => x.Last().Value));

        // Columns: abhi ke form ke custom fields, phir wo labels jo purane jawabon me hain (field hat/badal gaya ho to)
        var labels = (await _formFields.GetByEventAsync(eventId))
            .Where(f => f.SystemKey == null)
            .Select(f => f.Label)
            .ToList();
        foreach (var label in answersByRegistration.Values.SelectMany(d => d.Keys))
            if (!labels.Contains(label, StringComparer.OrdinalIgnoreCase)) labels.Add(label);

        var sb = new StringBuilder();
        var headers = new List<string> { "Registration ID", "Full Name", "Email", "Phone", "Ticket", "Registered On (IST)" };
        headers.AddRange(labels);
        sb.AppendLine(string.Join(",", headers.Select(Cell)));

        foreach (var r in rows)
        {
            var cells = new List<string?>
            {
                r.RegistrationCode, r.FullName, r.Email, r.Phone, r.TicketName,
                AppClock.FromUtc(r.CreatedAt).ToString("yyyy-MM-dd HH:mm")
            };

            answersByRegistration.TryGetValue(r.Id, out var answers);
            foreach (var label in labels)
                cells.Add(answers != null && answers.TryGetValue(label, out var value) ? value : null);

            sb.AppendLine(string.Join(",", cells.Select(Cell)));
        }

        // BOM isliye ki Excel Hindi/Unicode naam sahi dikhaye
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        var fileName = $"{ev.Slug}-participants-{AppClock.Now:yyyyMMdd-HHmm}.csv";
        return new CsvExport(fileName, bytes);
    }

    /// CSV ka ek cell: gadbad characters quote karta hai, aur Excel formula injection rokta hai.
    private static string Cell(string? value)
    {
        var v = value ?? string.Empty;

        // "=cmd|..." jaisa text Excel me formula ban sakta hai, isliye aage ' laga dete hain.
        // Asli number (jaise -5) ko chhedte nahi.
        if (v.Length > 0 && "=+-@\t\r".Contains(v[0])
            && !decimal.TryParse(v, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
        {
            v = "'" + v;
        }

        return v.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0
            ? "\"" + v.Replace("\"", "\"\"") + "\""
            : v;
    }

    // ---------- Helpers ----------

    private static ParticipantFilter Normalize(ParticipantFilter f, List<TicketCategory> categories)
    {
        var q = f.Q?.Trim();
        if (string.IsNullOrEmpty(q)) q = null;
        else if (q.Length > 100) q = q[..100];

        var from = f.From?.Date;
        var to = f.To?.Date;
        if (from != null && to != null && from > to) (from, to) = (to, from);   // ulte diye ho to palat do

        return new ParticipantFilter
        {
            Q = q,
            TicketId = f.TicketId != null && categories.Any(c => c.Id == f.TicketId) ? f.TicketId : null,
            From = from,
            To = to,
            Page = Math.Max(1, f.Page)
        };
    }

    private static ParticipantQuery ToQuery(ParticipantFilter f, int eventId, int organizationId, int pageSize) => new()
    {
        EventId = eventId,
        OrganizationId = organizationId,
        Search = f.Q == null ? null : EscapeLike(f.Q),
        TicketCategoryId = f.TicketId,
        // Din IST ke hisaab se: us din ki shuruaat se agle din ki shuruaat tak
        FromUtc = f.From == null ? null : AppClock.ToUtc(f.From.Value),
        ToUtc = f.To == null ? null : AppClock.ToUtc(f.To.Value.AddDays(1)),
        Page = f.Page,
        PageSize = pageSize
    };

    // 100% ko "100 percent" ki jagah wildcard na maan le
    private static string EscapeLike(string s) =>
        s.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
}