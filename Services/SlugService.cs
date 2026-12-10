using System.Text.RegularExpressions;
using EventMgmtRegn.Interfaces;

namespace EventMgmtRegn.Services;

public class SlugService : ISlugService
{
    private readonly IEventRepository _events;
    public SlugService(IEventRepository events) => _events = events;

    public async Task<string> GenerateUniqueAsync(string name)
    {
        var baseSlug = Slugify(name);
        var slug = baseSlug;
        var counter = 2;

        while (await _events.SlugExistsAsync(slug))
            slug = $"{baseSlug}-{counter++}";

        return slug;
    }

    private static string Slugify(string text)
    {
        var s = text.Trim().ToLowerInvariant();
        s = Regex.Replace(s, @"[^a-z0-9\s-]", "");   // special characters hatao
        s = Regex.Replace(s, @"[\s-]+", "-").Trim('-'); // space ko hyphen
        return string.IsNullOrEmpty(s) ? "event" : s;
    }
}