using EventMgmtRegn.Data;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.Entities;
using EventMgmtRegn.Models.ViewModels;
using Microsoft.Data.SqlClient;

namespace EventMgmtRegn.Repositories;

public class EventRepository : IEventRepository
{
    private const string Proc = "sp_Event";

    private readonly IDbHelper _db;
    public EventRepository(IDbHelper db) => _db = db;

    private static SqlParameter P(string name, object? value) => DbHelper.Param(name, value);

    // Create aur Update dono me jo parameters same hain
    private static List<SqlParameter> CommonParams(Event e) => new()
    {
        P("@OrganizationId", e.OrganizationId),
        P("@Name", e.Name),
        P("@Description", e.Description),
        P("@Category", e.Category),
        P("@EventDate", e.EventDate),
        P("@StartTime", e.StartTime),
        P("@EndTime", e.EndTime),
        P("@Mode", e.Mode),
        P("@Venue", e.Venue),
        P("@OrganizerName", e.OrganizerName),
        P("@ContactEmail", e.ContactEmail),
        P("@ContactPhone", e.ContactPhone),
        P("@BannerPath", e.BannerPath),
        P("@LogoPath", e.LogoPath)
    };

    public async Task<int> CreateAsync(Event ev)
    {
        var p = CommonParams(ev);
        p.Add(P("@Action", "CREATE"));
        p.Add(P("@Slug", ev.Slug));
        return await _db.ScalarAsync<int>(Proc, p.ToArray());
    }

    public async Task<bool> UpdateAsync(Event ev)
    {
        var p = CommonParams(ev);
        p.Add(P("@Action", "UPDATE"));
        p.Add(P("@Id", ev.Id));
        return await _db.ScalarAsync<int>(Proc, p.ToArray()) > 0;
    }

    public async Task<Event?> GetByIdAsync(int id, int organizationId)
    {
        var list = await _db.QueryAsync(Proc, Map,
            P("@Action", "GET_BY_ID"), P("@Id", id), P("@OrganizationId", organizationId));
        return list.FirstOrDefault();
    }

    public Task<List<Event>> GetByOrganizationAsync(int organizationId) =>
        _db.QueryAsync(Proc, Map,
            P("@Action", "GET_BY_ORG"), P("@OrganizationId", organizationId));

    public Task<List<Event>> GetUpcomingAsync(int organizationId, int top) =>
        _db.QueryAsync(Proc, Map,
            P("@Action", "GET_UPCOMING"), P("@OrganizationId", organizationId), P("@Top", top));

    public Task<List<Event>> GetPastAsync(int organizationId, int top) =>
        _db.QueryAsync(Proc, Map,
            P("@Action", "GET_PAST"), P("@OrganizationId", organizationId), P("@Top", top));

    public async Task<bool> SlugExistsAsync(string slug) =>
        await _db.ScalarAsync<int>(Proc, P("@Action", "SLUG_EXISTS"), P("@Slug", slug)) == 1;

    public async Task<DashboardStats> GetStatsAsync(int organizationId)
    {
        var list = await _db.QueryAsync(Proc,
            r => new DashboardStats
            {
                TotalEvents = r.GetInt32(r.GetOrdinal("TotalEvents")),
                ActiveEvents = r.GetInt32(r.GetOrdinal("ActiveEvents")),
                TotalRegistrations = r.GetInt32(r.GetOrdinal("TotalRegistrations"))
            },
            P("@Action", "DASHBOARD_STATS"), P("@OrganizationId", organizationId));
        return list.FirstOrDefault() ?? new DashboardStats();
    }



    // Reader ki ek row -> Event object
    private static Event Map(SqlDataReader r)
    {
        string? Str(string col) { var i = r.GetOrdinal(col); return r.IsDBNull(i) ? null : r.GetString(i); }
        DateTime? Dt(string col) { var i = r.GetOrdinal(col); return r.IsDBNull(i) ? null : r.GetDateTime(i); }

        return new Event
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            OrganizationId = r.GetInt32(r.GetOrdinal("OrganizationId")),
            Name = r.GetString(r.GetOrdinal("Name")),
            Slug = r.GetString(r.GetOrdinal("Slug")),
            Description = Str("Description"),
            Category = Str("Category"),
            EventDate = r.GetDateTime(r.GetOrdinal("EventDate")),
            StartTime = r.GetTimeSpan(r.GetOrdinal("StartTime")),
            EndTime = r.GetTimeSpan(r.GetOrdinal("EndTime")),
            Mode = r.GetString(r.GetOrdinal("Mode")),
            Venue = Str("Venue"),
            OrganizerName = Str("OrganizerName"),
            ContactEmail = Str("ContactEmail"),
            ContactPhone = Str("ContactPhone"),
            BannerPath = Str("BannerPath"),
            LogoPath = Str("LogoPath"),
            Status = r.GetString(r.GetOrdinal("Status")),
            RegistrationClosed = r.GetBoolean(r.GetOrdinal("RegistrationClosed")),
            RegStartAt = Dt("RegStartAt"),
            RegEndAt = Dt("RegEndAt"),
            MaxRegistrations = r.GetInt32(r.GetOrdinal("MaxRegistrations")),
            CreatedAt = r.GetDateTime(r.GetOrdinal("CreatedAt")),
            RegistrationCount = r.GetInt32(r.GetOrdinal("RegistrationCount")),
            TakedownReason = Str("TakedownReason"),
            OrganizationIsActive = r.GetBoolean(r.GetOrdinal("OrganizationIsActive"))
        };
    }

    public async Task<bool> UpdateRegistrationSettingsAsync(int eventId, int organizationId,
    DateTime start, DateTime end, int max) =>
    await _db.ScalarAsync<int>(Proc,
        P("@Action", "UPDATE_REG_SETTINGS"),
        P("@Id", eventId),
        P("@OrganizationId", organizationId),
        P("@RegStartAt", start),
        P("@RegEndAt", end),
        P("@MaxRegistrations", max)) > 0;

    public async Task<Event?> GetPublishedBySlugAsync(string slug)
    {
        var list = await _db.QueryAsync(Proc, Map,
            P("@Action", "GET_PUBLIC_BY_SLUG"), P("@Slug", slug));
        return list.FirstOrDefault();
    }

    public async Task<bool> SetStatusAsync(int eventId, int organizationId, string status) =>
        await _db.ScalarAsync<int>(Proc,
            P("@Action", "SET_STATUS"),
            P("@Id", eventId),
            P("@OrganizationId", organizationId),
            P("@Status", status)) > 0;

    public async Task<bool> SetRegistrationClosedAsync(int eventId, int organizationId, bool closed) =>
        await _db.ScalarAsync<int>(Proc,
            P("@Action", "SET_REGISTRATION_CLOSED"),
            P("@Id", eventId),
            P("@OrganizationId", organizationId),
            P("@RegistrationClosed", closed)) > 0;

    public async Task<bool> DeleteAsync(int eventId, int organizationId) =>
    await _db.ScalarAsync<int>(Proc,
        P("@Action", "DELETE"),
        P("@Id", eventId),
        P("@OrganizationId", organizationId)) > 0;


}