using System.Text.Json;
using EventMgmtRegn.Data;
using EventMgmtRegn.Interfaces;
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

    public async Task<int> CreateAsync(NewRegistration x) =>
        await _db.ScalarAsync<int>(Proc,
            P("@Action", "CREATE"),
            P("@EventId", x.EventId),
            P("@TicketCategoryId", x.TicketCategoryId),
            P("@RegistrationCode", x.Code),
            P("@FullName", x.FullName),
            P("@Email", x.Email),
            P("@Phone", x.Phone),
            P("@AnswersJson", JsonSerializer.Serialize(x.Answers)));

    public async Task<RegistrationDetails?> GetByCodeAsync(string slug, string code)
    {
        var list = await _db.QueryAsync(Proc, MapDetails,
            P("@Action", "GET_BY_CODE"), P("@Slug", slug), P("@RegistrationCode", code));
        return list.FirstOrDefault();
    }

    private static RegistrationDetails MapDetails(SqlDataReader r)
    {
        string? S(string c) { var i = r.GetOrdinal(c); return r.IsDBNull(i) ? null : r.GetString(i); }

        return new RegistrationDetails
        {
            Code = r.GetString(r.GetOrdinal("RegistrationCode")),
            FullName = r.GetString(r.GetOrdinal("FullName")),
            Email = r.GetString(r.GetOrdinal("Email")),
            TicketName = r.GetString(r.GetOrdinal("TicketName")),
            EventName = r.GetString(r.GetOrdinal("EventName")),
            Slug = r.GetString(r.GetOrdinal("Slug")),
            EventDate = r.GetDateTime(r.GetOrdinal("EventDate")),
            StartTime = r.GetTimeSpan(r.GetOrdinal("StartTime")),
            Mode = r.GetString(r.GetOrdinal("Mode")),
            Venue = S("Venue"),
            ContactEmail = S("ContactEmail")
        };
    }
}