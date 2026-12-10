using EventMgmtRegn.Data;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.Entities;
using Microsoft.Data.SqlClient;

namespace EventMgmtRegn.Repositories;

public class OrganizationRepository : IOrganizationRepository
{
    private const string Proc = "sp_Organization";   // is table ka ek hi procedure

    private readonly IDbHelper _db;
    public OrganizationRepository(IDbHelper db) => _db = db;

    public async Task<Organization?> GetByIdAsync(int id)
    {
        var list = await _db.QueryAsync(Proc, Map,
            DbHelper.Param("@Action", "GET_BY_ID"),
            DbHelper.Param("@Id", id));
        return list.FirstOrDefault();
    }

    public async Task<Organization?> GetByEmailAsync(string email)
    {
        var list = await _db.QueryAsync(Proc, Map,
            DbHelper.Param("@Action", "GET_BY_EMAIL"),
            DbHelper.Param("@Email", email.ToLower()));
        return list.FirstOrDefault();
    }

    public async Task<bool> EmailExistsAsync(string email) =>
        await _db.ScalarAsync<int>(Proc,
            DbHelper.Param("@Action", "EMAIL_EXISTS"),
            DbHelper.Param("@Email", email.ToLower())) == 1;

    public async Task<int> CreateAsync(Organization org) =>
        await _db.ScalarAsync<int>(Proc,
            DbHelper.Param("@Action", "REGISTER"),
            DbHelper.Param("@Name", org.Name),
            DbHelper.Param("@Email", org.Email.ToLower()),
            DbHelper.Param("@Phone", org.Phone),
            DbHelper.Param("@PasswordHash", org.PasswordHash),
            DbHelper.Param("@LogoPath", org.LogoPath),
            DbHelper.Param("@Description", org.Description));

    // Reader ki ek row -> Organization object
    private static Organization Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        Name = r.GetString(r.GetOrdinal("Name")),
        Email = r.GetString(r.GetOrdinal("Email")),
        Phone = r.GetString(r.GetOrdinal("Phone")),
        PasswordHash = r.GetString(r.GetOrdinal("PasswordHash")),
        LogoPath = r.IsDBNull(r.GetOrdinal("LogoPath")) ? null : r.GetString(r.GetOrdinal("LogoPath")),
        Description = r.IsDBNull(r.GetOrdinal("Description")) ? null : r.GetString(r.GetOrdinal("Description")),
        Role = r.GetString(r.GetOrdinal("Role")),
        IsActive = r.GetBoolean(r.GetOrdinal("IsActive")),
        CreatedAt = r.GetDateTime(r.GetOrdinal("CreatedAt"))
    };
}