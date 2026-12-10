using EventMgmtRegn.Data;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.Entities;
using Microsoft.Data.SqlClient;

namespace EventMgmtRegn.Repositories;

public class TicketCategoryRepository : ITicketCategoryRepository
{
    private const string Proc = "sp_TicketCategory";

    private readonly IDbHelper _db;
    public TicketCategoryRepository(IDbHelper db) => _db = db;

    private static SqlParameter P(string name, object? value) => DbHelper.Param(name, value);

    public Task<List<TicketCategory>> GetByEventAsync(int eventId) =>
        _db.QueryAsync(Proc, Map, P("@Action", "GET_BY_EVENT"), P("@EventId", eventId));

    public async Task<int> AddAsync(TicketCategory c) =>
        await _db.ScalarAsync<int>(Proc,
            P("@Action", "ADD"), P("@EventId", c.EventId), P("@Name", c.Name), P("@Quantity", c.Quantity));

    public async Task<int> UpdateAsync(TicketCategory c) =>
        await _db.ScalarAsync<int>(Proc,
            P("@Action", "UPDATE"), P("@Id", c.Id), P("@EventId", c.EventId),
            P("@Name", c.Name), P("@Quantity", c.Quantity));

    public async Task<int> DeleteAsync(int id, int eventId) =>
        await _db.ScalarAsync<int>(Proc, P("@Action", "DELETE"), P("@Id", id), P("@EventId", eventId));

    private static TicketCategory Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("Id")),
        EventId = r.GetInt32(r.GetOrdinal("EventId")),
        Name = r.GetString(r.GetOrdinal("Name")),
        Quantity = r.GetInt32(r.GetOrdinal("Quantity")),
        SortOrder = r.GetInt32(r.GetOrdinal("SortOrder")),
        RegisteredCount = r.GetInt32(r.GetOrdinal("RegisteredCount"))
    };
}