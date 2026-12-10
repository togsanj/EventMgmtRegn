using EventMgmtRegn.Data;
using EventMgmtRegn.Interfaces;
using EventMgmtRegn.Models.Entities;
using Microsoft.Data.SqlClient;

namespace EventMgmtRegn.Repositories;

public class LandingPageRepository : ILandingPageRepository
{
    private const string Proc = "sp_LandingPage";

    private readonly IDbHelper _db;
    public LandingPageRepository(IDbHelper db) => _db = db;

    private static SqlParameter P(string name, object? value) => DbHelper.Param(name, value);

    public async Task<LandingPage?> GetAsync(int eventId)
    {
        var list = await _db.QueryAsync(Proc, Map, P("@Action", "GET"), P("@EventId", eventId));
        return list.FirstOrDefault();
    }

    public async Task SaveAsync(LandingPage p) =>
        await _db.ScalarAsync<int>(Proc,
            P("@Action", "SAVE"),
            P("@EventId", p.EventId),
            P("@Template", p.Template),
            P("@HeadingText", p.HeadingText),
            P("@Tagline", p.Tagline),
            P("@PrimaryColor", p.PrimaryColor),
            P("@BackgroundColor", p.BackgroundColor),
            P("@FontFamily", p.FontFamily),
            P("@HeroImagePath", p.HeroImagePath));

    private static LandingPage Map(SqlDataReader r)
    {
        string? S(string col) { var i = r.GetOrdinal(col); return r.IsDBNull(i) ? null : r.GetString(i); }

        return new LandingPage
        {
            EventId = r.GetInt32(r.GetOrdinal("EventId")),
            Template = r.GetString(r.GetOrdinal("Template")),
            HeadingText = S("HeadingText"),
            Tagline = S("Tagline"),
            PrimaryColor = r.GetString(r.GetOrdinal("PrimaryColor")),
            BackgroundColor = r.GetString(r.GetOrdinal("BackgroundColor")),
            FontFamily = r.GetString(r.GetOrdinal("FontFamily")),
            HeroImagePath = S("HeroImagePath")
        };
    }
}