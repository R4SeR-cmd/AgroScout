using Microsoft.AspNetCore.Identity;
using User.BLL.Constants;
using User.BLL.DTO;
using User.BLL.Services.Interfaces;

namespace User.BLL.Services;

public class UserService : IUserService
{
    private readonly UserManager<User.DAL.Entity.User> _userManager;

    public UserService(UserManager<User.DAL.Entity.User> userManager)
    {
        _userManager = userManager;
    }

    public async Task RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedRole = UserRoles.Normalize(request.Role);

        var user = new User.DAL.Entity.User
        {
            Email = request.Email,
            Role = normalizedRole,
            CreatedAt = DateTime.UtcNow,
            UserName = request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }

        if (!await _userManager.IsInRoleAsync(user, normalizedRole))
        {
            await _userManager.AddToRoleAsync(user, normalizedRole);
        }
    }
}
