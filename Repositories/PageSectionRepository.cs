using System.Text.Json;
using EventMgmtRegn.Data;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.Entities;
using Microsoft.Data.SqlClient;

namespace EventMgmtRegn.Repositories;

public class PageSectionRepository : IPageSectionRepository
{
    private const string Proc = "sp_PageSection";

    private readonly IDbHelper _db;
    public PageSectionRepository(IDbHelper db) => _db = db;

    private static SqlParameter P(string name, object? value) => DbHelper.Param(name, value);

    public Task<List<PageSection>> GetByEventAsync(int eventId) =>
        _db.QueryAsync(Proc, Map, P("@Action", "GET_BY_EVENT"), P("@EventId", eventId));

    public async Task<PageSection?> GetByIdAsync(int id, int eventId)
    {
        var list = await _db.QueryAsync(Proc, Map,
            P("@Action", "GET_BY_ID"), P("@Id", id), P("@EventId", eventId));
        return list.FirstOrDefault();
    }

    public async Task<int> AddAsync(PageSection s) =>
        await _db.ScalarAsync<int>(Proc,
            P("@Action", "ADD"),
            P("@EventId", s.EventId),
            P("@SectionType", s.SectionType),
            P("@Title", s.Title),
            P("@Body", s.Body),
            P("@ItemsJson", ToJson(s.Items)),
            P("@ImagePath", s.ImagePath));

    public async Task<bool> UpdateAsync(PageSection s) =>
        await _db.ScalarAsync<int>(Proc,
            P("@Action", "UPDATE"),
            P("@Id", s.Id),
            P("@EventId", s.EventId),
            P("@Title", s.Title),
            P("@Body", s.Body),
            P("@ItemsJson", ToJson(s.Items)),
            P("@ImagePath", s.ImagePath),
            P("@IsVisible", s.IsVisible)) > 0;

    public async Task<bool> DeleteAsync(int id, int eventId) =>
        await _db.ScalarAsync<int>(Proc, P("@Action", "DELETE"), P("@Id", id), P("@EventId", eventId)) > 0;

    public async Task<bool> MoveAsync(int id, int eventId, bool up) =>
        await _db.ScalarAsync<int>(Proc,
            P("@Action", up ? "MOVE_UP" : "MOVE_DOWN"), P("@Id", id), P("@EventId", eventId)) > 0;

    public async Task<bool> ToggleVisibilityAsync(int id, int eventId) =>
        await _db.ScalarAsync<int>(Proc, P("@Action", "TOGGLE_VISIBLE"), P("@Id", id), P("@EventId", eventId)) > 0;

    private static string? ToJson(List<SectionItem> items) =>
        items.Count == 0 ? null : JsonSerializer.Serialize(items);

    private static List<SectionItem> FromJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new();
        try { return JsonSerializer.Deserialize<List<SectionItem>>(json) ?? new(); }
        catch (JsonException) { return new(); }   // kharab JSON se page na toote
    }

    private static PageSection Map(SqlDataReader r)
    {
        string? S(string col) { var i = r.GetOrdinal(col); return r.IsDBNull(i) ? null : r.GetString(i); }

        return new PageSection
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            EventId = r.GetInt32(r.GetOrdinal("EventId")),
            SectionType = r.GetString(r.GetOrdinal("SectionType")),
            Title = r.GetString(r.GetOrdinal("Title")),
            Body = S("Body"),
            Items = FromJson(S("ItemsJson")),
            ImagePath = S("ImagePath"),
            SortOrder = r.GetInt32(r.GetOrdinal("SortOrder")),
            IsVisible = r.GetBoolean(r.GetOrdinal("IsVisible"))
        };
    }
}