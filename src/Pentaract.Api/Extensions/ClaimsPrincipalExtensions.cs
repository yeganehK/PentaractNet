using System.Security.Claims;

namespace Pentaract.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var claim = principal.FindFirst(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User ID not found in claims.");
        return Guid.Parse(claim.Value);
    }

    public static string GetEmail(this ClaimsPrincipal principal)
    {
        var claim = principal.FindFirst(ClaimTypes.Email)
            ?? throw new UnauthorizedAccessException("Email not found in claims.");
        return claim.Value;
    }
}
