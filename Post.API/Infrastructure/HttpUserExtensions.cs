using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Post.API.Infrastructure;

internal static class HttpUserExtensions
{
    internal static Guid GetAgroScoutUserId(this ClaimsPrincipal user)
    {
        var sub =
            user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? user.FindFirstValue("sub");
        return Guid.TryParse(sub, out var id) ? id : Guid.Empty;
    }
}
