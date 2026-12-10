using System.Data;
using System.Text.Json;
using EventMgmtRegn.Data;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.Entities;
using Microsoft.Data.SqlClient;

namespace EventMgmtRegn.Repositories;

public class FormFieldRepository : IFormFieldRepository
{
    private const string Proc = "sp_FormField";

    private readonly IDbHelper _db;
    public FormFieldRepository(IDbHelper db) => _db = db;

    private static SqlParameter P(string name, object? value) => DbHelper.Param(name, value);

    private static SqlParameter Dec(string name, decimal? value) =>
        new(name, SqlDbType.Decimal)
        {
            Precision = 18,
            Scale = 2,
            Value = value.HasValue ? value.Value : DBNull.Value
        };

    public Task<List<FormField>> GetByEventAsync(int eventId) =>
        _db.QueryAsync(Proc, Map, P("@Action", "GET_BY_EVENT"), P("@EventId", eventId));

    public async Task SeedDefaultsAsync(int eventId) =>
        await _db.ScalarAsync<int>(Proc, P("@Action", "SEED_DEFAULTS"), P("@EventId", eventId));

    // Add aur Update dono me same parameters
    private static List<SqlParameter> CommonParams(FormField f) => new()
    {
        P("@EventId", f.EventId),
        P("@Label", f.Label),
        P("@FieldType", f.FieldType),
        P("@IsRequired", f.IsRequired),
        P("@OptionsJson", f.Options.Count == 0 ? null : JsonSerializer.Serialize(f.Options)),
        P("@MinLength", f.MinLength),
        P("@MaxLength", f.MaxLength),
        Dec("@MinValue", f.MinValue),
        Dec("@MaxValue", f.MaxValue)
    };

    public async Task<int> AddAsync(FormField f)
    {
        var p = CommonParams(f);
        p.Add(P("@Action", "ADD"));
        p.Add(P("@SystemKey", f.SystemKey));
        return await _db.ScalarAsync<int>(Proc, p.ToArray());
    }

    public async Task<bool> UpdateAsync(FormField f)
    {
        var p = CommonParams(f);
        p.Add(P("@Action", "UPDATE"));
        p.Add(P("@Id", f.Id));
        return await _db.ScalarAsync<int>(Proc, p.ToArray()) > 0;
    }

    public async Task<bool> DeleteAsync(int id, int eventId) =>
        await _db.ScalarAsync<int>(Proc, P("@Action", "DELETE"), P("@Id", id), P("@EventId", eventId)) > 0;

    public async Task<bool> MoveAsync(int id, int eventId, bool up) =>
        await _db.ScalarAsync<int>(Proc,
            P("@Action", up ? "MOVE_UP" : "MOVE_DOWN"), P("@Id", id), P("@EventId", eventId)) > 0;

    private static List<string> OptionsFromJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new();
        try { return JsonSerializer.Deserialize<List<string>>(json) ?? new(); }
        catch (JsonException) { return new(); }
    }

    private static FormField Map(SqlDataReader r)
    {
        string? S(string c) { var i = r.GetOrdinal(c); return r.IsDBNull(i) ? null : r.GetString(i); }
        int? I(string c) { var i = r.GetOrdinal(c); return r.IsDBNull(i) ? null : r.GetInt32(i); }
        decimal? D(string c) { var i = r.GetOrdinal(c); return r.IsDBNull(i) ? null : r.GetDecimal(i); }

        return new FormField
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            EventId = r.GetInt32(r.GetOrdinal("EventId")),
            SystemKey = S("SystemKey"),
            Label = r.GetString(r.GetOrdinal("Label")),
            FieldType = r.GetString(r.GetOrdinal("FieldType")),
            IsRequired = r.GetBoolean(r.GetOrdinal("IsRequired")),
            Options = OptionsFromJson(S("OptionsJson")),
            MinLength = I("MinLength"),
            MaxLength = I("MaxLength"),
            MinValue = D("MinValue"),
            MaxValue = D("MaxValue"),
            SortOrder = r.GetInt32(r.GetOrdinal("SortOrder"))
        };
    }
}