using EventMgmtRegn.Data;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models;
using Microsoft.Data.SqlClient;

namespace EventMgmtRegn.Repositories;

public class AdminRepository : IAdminRepository
{
    private const string Proc = "sp_Admin";

    private readonly IDbHelper _db;
    public AdminRepository(IDbHelper db) => _db = db;

    private static SqlParameter P(string name, object? value) => DbHelper.Param(name, value);

    // ---------- Login aur seed ----------

    public async Task<AdminAccount?> GetAdminByEmailAsync(string email)
    {
        var list = await _db.QueryAsync(Proc,
            r => new AdminAccount(
                r.GetInt32(r.GetOrdinal("Id")),
                r.GetString(r.GetOrdinal("Name")),
                r.GetString(r.GetOrdinal("Email")),
                r.GetString(r.GetOrdinal("PasswordHash")),
                r.GetBoolean(r.GetOrdinal("IsActive"))),
            P("@Action", "GET_ADMIN_BY_EMAIL"), P("@Email", email));
        return list.FirstOrDefault();
    }

    public async Task<int> SeedAdminAsync(string name, string email, string phone, string passwordHash) =>
        await _db.ScalarAsync<int>(Proc,
            P("@Action", "SEED_ADMIN"), P("@Name", name), P("@Email", email),
            P("@Phone", phone), P("@PasswordHash", passwordHash));

    // ---------- Stats ----------

    public async Task<PlatformStats> GetStatsAsync()
    {
        var list = await _db.QueryAsync(Proc,
            r => new PlatformStats
            {
                TotalOrganizations = r.GetInt32(r.GetOrdinal("TotalOrganizations")),
                ActiveOrganizations = r.GetInt32(r.GetOrdinal("ActiveOrganizations")),
                TotalEvents = r.GetInt32(r.GetOrdinal("TotalEvents")),
                PublishedEvents = r.GetInt32(r.GetOrdinal("PublishedEvents")),
                TakenDownEvents = r.GetInt32(r.GetOrdinal("TakenDownEvents")),
                TotalRegistrations = r.GetInt32(r.GetOrdinal("TotalRegistrations"))
            },
            P("@Action", "PLATFORM_STATS"));
        return list.FirstOrDefault() ?? new PlatformStats();
    }

    // ---------- Organizations ----------

    private static List<SqlParameter> OrgParams(AdminOrgQuery q) => new()
    {
        P("@Search", q.Search),
        P("@Active", q.Active)
    };

    public async Task<int> CountOrganizationsAsync(AdminOrgQuery q)
    {
        var p = OrgParams(q);
        p.Add(P("@Action", "ORG_COUNT"));
        return await _db.ScalarAsync<int>(Proc, p.ToArray());
    }

    public Task<List<OrganizationRow>> SearchOrganizationsAsync(AdminOrgQuery q)
    {
        var p = OrgParams(q);
        p.Add(P("@Action", "ORG_SEARCH"));
        p.Add(P("@PageNumber", q.Page));
        p.Add(P("@PageSize", q.PageSize));
        return _db.QueryAsync(Proc,
            r => new OrganizationRow
            {
                Id = r.GetInt32(r.GetOrdinal("Id")),
                Name = r.GetString(r.GetOrdinal("Name")),
                Email = r.GetString(r.GetOrdinal("Email")),
                Phone = r.GetString(r.GetOrdinal("Phone")),
                IsActive = r.GetBoolean(r.GetOrdinal("IsActive")),
                CreatedAt = r.GetDateTime(r.GetOrdinal("CreatedAt")),
                EventCount = r.GetInt32(r.GetOrdinal("EventCount")),
                RegistrationCount = r.GetInt32(r.GetOrdinal("RegistrationCount"))
            },
            p.ToArray());
    }

    public async Task<bool> SetOrganizationActiveAsync(int id, bool active) =>
        await _db.ScalarAsync<int>(Proc,
            P("@Action", "ORG_SET_ACTIVE"), P("@Id", id), P("@Active", active)) > 0;

    // ---------- Events ----------

    private static List<SqlParameter> EventParams(AdminEventQuery q) => new()
    {
        P("@Search", q.Search),
        P("@Status", q.Status),
        P("@OrganizationId", q.OrganizationId)
    };

    public async Task<int> CountEventsAsync(AdminEventQuery q)
    {
        var p = EventParams(q);
        p.Add(P("@Action", "EVENT_COUNT"));
        return await _db.ScalarAsync<int>(Proc, p.ToArray());
    }

    public Task<List<AdminEventRow>> SearchEventsAsync(AdminEventQuery q)
    {
        var p = EventParams(q);
        p.Add(P("@Action", "EVENT_SEARCH"));
        p.Add(P("@PageNumber", q.Page));
        p.Add(P("@PageSize", q.PageSize));
        return _db.QueryAsync(Proc, MapEvent, p.ToArray());
    }

    public async Task<AdminEventRow?> GetEventAsync(int id)
    {
        var list = await _db.QueryAsync(Proc, MapEvent, P("@Action", "EVENT_GET"), P("@Id", id));
        return list.FirstOrDefault();
    }

    public async Task<bool> TakedownEventAsync(int id, string reason) =>
        await _db.ScalarAsync<int>(Proc,
            P("@Action", "EVENT_TAKEDOWN"), P("@Id", id), P("@Reason", reason)) > 0;

    public async Task<bool> RestoreEventAsync(int id) =>
        await _db.ScalarAsync<int>(Proc, P("@Action", "EVENT_RESTORE"), P("@Id", id)) > 0;

    private static AdminEventRow MapEvent(SqlDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        Name = r.GetString(r.GetOrdinal("Name")),
        Slug = r.GetString(r.GetOrdinal("Slug")),
        EventDate = r.GetDateTime(r.GetOrdinal("EventDate")),
        Status = r.GetString(r.GetOrdinal("Status")),
        TakedownReason = r.IsDBNull(r.GetOrdinal("TakedownReason")) ? null : r.GetString(r.GetOrdinal("TakedownReason")),
        CreatedAt = r.GetDateTime(r.GetOrdinal("CreatedAt")),
        OrganizationId = r.GetInt32(r.GetOrdinal("OrganizationId")),
        OrganizationName = r.GetString(r.GetOrdinal("OrganizationName")),
        OrganizationIsActive = r.GetBoolean(r.GetOrdinal("OrganizationIsActive")),
        RegistrationCount = r.GetInt32(r.GetOrdinal("RegistrationCount"))
    };
}