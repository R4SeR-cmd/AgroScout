using System.Security.Claims;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Identity;
using User.DAL.Entity;

namespace User.API.Services;

public class AgroScoutProfileService : IProfileService
{
    private readonly UserManager<User.DAL.Entity.User> _userManager;

    public AgroScoutProfileService(UserManager<User.DAL.Entity.User> userManager)
    {
        _userManager = userManager;
    }

    public async Task GetProfileDataAsync(ProfileDataRequestContext context)
    {
        var user = await _userManager.GetUserAsync(context.Subject);
        if (user is null)
            return;

        var claims = new List<Claim>
        {
            new("role", user.Role),
            new(ClaimTypes.Role, user.Role)
        };

        context.IssuedClaims.AddRange(claims);
    }

    public async Task IsActiveAsync(IsActiveContext context)
    {
        var user = await _userManager.GetUserAsync(context.Subject);
        context.IsActive = user is not null;
    }
}
