using System.Security.Claims;

namespace Identity.Api.Infrastructure;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue("sub");
        if (!Guid.TryParse(value, out var userId))
        {
            throw new AppException(401, "Unauthorized", "The access token does not contain a valid user id.");
        }

        return userId;
    }
}
