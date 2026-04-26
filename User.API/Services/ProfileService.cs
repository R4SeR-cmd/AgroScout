using System.Security.Claims;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Identity;
using User.DAL.Entity;

namespace User.API.Services;

public class ProfileService : IProfileService
{
    private readonly UserManager<User.DAL.Entity.User> _userManager;

    public ProfileService(UserManager<User.DAL.Entity.User> userManager)
    {
        _userManager = userManager;
    }

    public async Task GetProfileDataAsync(ProfileDataRequestContext context)
    {
        var user = await GetUserFromSubjectAsync(context.Subject);
        if (user is null)
            return;

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? user.Role;

        var fullName = $"{user.FirstName} {user.LastName}".Trim();

        var claims = new List<Claim>
        {
            new("role", role),
            new(ClaimTypes.Role, role),
            new("given_name", user.FirstName),
            new("family_name", user.LastName),
            new("name", string.IsNullOrEmpty(fullName) ? user.Email ?? user.UserName ?? "" : fullName),
            new(ClaimTypes.GivenName, user.FirstName),
            new(ClaimTypes.Surname, user.LastName),
            new(ClaimTypes.Name, string.IsNullOrEmpty(fullName) ? user.Email ?? user.UserName ?? "" : fullName),
        };

        context.IssuedClaims.AddRange(claims);
    }

    public async Task IsActiveAsync(IsActiveContext context)
    {
        var user = await GetUserFromSubjectAsync(context.Subject);
        context.IsActive = user is not null;
    }

    private async Task<User.DAL.Entity.User?> GetUserFromSubjectAsync(ClaimsPrincipal subject)
    {
        var sub = subject.FindFirst("sub")?.Value;
        if (string.IsNullOrEmpty(sub))
            return null;

        return await _userManager.FindByIdAsync(sub);
    }
}
