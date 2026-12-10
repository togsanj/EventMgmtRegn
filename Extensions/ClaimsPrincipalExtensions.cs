using System.Security.Claims;

namespace EventMgmtRegn.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetOrganizationId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? throw new InvalidOperationException("OrganizationId claim is missing."));
}