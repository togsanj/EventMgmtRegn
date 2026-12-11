using System.Security.Claims;
using EventMgmtRegn.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Memory;

namespace EventMgmtRegn.Extensions;

public static class OrganizationSessionValidator
{
    public static string CacheKey(int organizationId) => $"org-active-{organizationId}";

    public static async Task ValidateAsync(CookieValidatePrincipalContext context)
    {
        if (!int.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var orgId))
        {
            await RejectAsync(context);
            return;
        }

        var cache = context.HttpContext.RequestServices.GetRequiredService<IMemoryCache>();
        if (!cache.TryGetValue(CacheKey(orgId), out bool active))
        {
            var repo = context.HttpContext.RequestServices.GetRequiredService<IOrganizationRepository>();
            var org = await repo.GetByIdAsync(orgId);
            active = org is { IsActive: true };
            cache.Set(CacheKey(orgId), active, TimeSpan.FromSeconds(30));
        }

        if (!active) await RejectAsync(context);
    }

    private static async Task RejectAsync(CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}