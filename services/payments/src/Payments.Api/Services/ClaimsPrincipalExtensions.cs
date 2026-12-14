using System.Security.Claims;

namespace Payments.Api.Services;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirst("sub")?.Value
            ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(value) || !Guid.TryParse(value, out var userId))
        {
            throw new UnauthorizedAccessException("The access token does not contain a valid user id.");
        }

        return userId;
    }

    public static bool IsAdmin(this ClaimsPrincipal principal) =>
        principal.FindFirst("role")?.Value == "Admin" || principal.IsInRole("Admin");
}
