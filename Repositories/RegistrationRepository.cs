using System.Text.Json;
using EventMgmtRegn.Data;
using EventMgmtRegn.Extensions;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;
using Microsoft.Data.SqlClient;

namespace EventMgmtRegn.Repositories;

public class RegistrationRepository : IRegistrationRepository
{
    private const string Proc = "sp_Registration";

    private readonly IDbHelper _db;
    public RegistrationRepository(IDbHelper db) => _db = db;

    private static SqlParameter P(string name, object? value) => DbHelper.Param(name, value);

    public Task<List<RecentRegistration>> GetRecentByOrganizationAsync(int organizationId, int top) =>
        _db.QueryAsync(Proc,
            r => new RecentRegistration
            {
                Id = r.GetInt32(r.GetOrdinal("Id")),
                RegistrationCode = r.GetString(r.GetOrdinal("RegistrationCode")),
                FullName = r.GetString(r.GetOrdinal("FullName")),
                Email = r.GetString(r.GetOrdinal("Email")),
                EventId = r.GetInt32(r.GetOrdinal("EventId")),
                EventName = r.GetString(r.GetOrdinal("EventName")),
                TicketName = r.GetString(r.GetOrdinal("TicketName")),
                CreatedAt = r.GetDateTime(r.GetOrdinal("CreatedAt"))
            },
            P("@Action", "GET_RECENT_BY_ORG"),
            P("@OrganizationId", organizationId),
            P("@Top", top));

    public async Task<int> CreateAsync(NewRegistration r) =>
        await _db.ScalarAsync<int>(Proc,
            P("@Action", "CREATE"),
            P("@EventId", r.EventId),
            P("@TicketCategoryId", r.TicketCategoryId),
            P("@RegistrationCode", r.Code),
            P("@FullName", r.FullName),
            P("@Email", r.Email),
            P("@Phone", r.Phone),
            P("@AnswersJson", JsonSerializer.Serialize(r.Answers)),
            P("@Now", AppClock.Now));   // window ka faisla IST me, SQL isi time se compare karta hai

    public async Task<RegistrationReceipt?> GetByCodeAsync(string code)
    {
        var list = await _db.QueryAsync(Proc, MapReceipt,
            P("@Action", "GET_BY_CODE"), P("@RegistrationCode", code));
        return list.FirstOrDefault();
    }

    private static RegistrationReceipt MapReceipt(SqlDataReader r)
    {
        string? S(string c) { var i = r.GetOrdinal(c); return r.IsDBNull(i) ? null : r.GetString(i); }

        return new RegistrationReceipt
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            RegistrationCode = r.GetString(r.GetOrdinal("RegistrationCode")).Trim(),
            FullName = r.GetString(r.GetOrdinal("FullName")),
            Email = r.GetString(r.GetOrdinal("Email")),
            Phone = S("Phone"),
            CreatedAt = r.GetDateTime(r.GetOrdinal("CreatedAt")),
            EventId = r.GetInt32(r.GetOrdinal("EventId")),
            EventName = r.GetString(r.GetOrdinal("EventName")),
            Slug = r.GetString(r.GetOrdinal("Slug")),
            EventDate = r.GetDateTime(r.GetOrdinal("EventDate")),
            StartTime = r.GetTimeSpan(r.GetOrdinal("StartTime")),
            EndTime = r.GetTimeSpan(r.GetOrdinal("EndTime")),
            Mode = r.GetString(r.GetOrdinal("Mode")),
            Venue = S("Venue"),
            OrganizerName = S("OrganizerName"),
            ContactEmail = S("ContactEmail"),
            ContactPhone = S("ContactPhone"),
            TicketName = r.GetString(r.GetOrdinal("TicketName"))
        };
    }
}