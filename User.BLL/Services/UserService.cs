using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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
        var first = (request.FirstName ?? "").Trim();
        var last = (request.LastName ?? "").Trim();
        if (first.Length == 0 || last.Length == 0)
            throw new ArgumentException("Ім'я та прізвище обов'язкові.");

        var normalizedRole = UserRoles.Normalize(request.Role);

        var user = new User.DAL.Entity.User
        {
            Email = request.Email.Trim(),
            FirstName = first,
            LastName = last,
            Role = normalizedRole,
            CreatedAt = DateTime.UtcNow,
            UserName = request.Email.Trim()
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

    public async Task<IReadOnlyList<UserPublicProfileDto>> GetPublicProfilesByIdsAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
            return Array.Empty<UserPublicProfileDto>();

        var idSet = ids as HashSet<Guid> ?? ids.ToHashSet();
        var users = await _userManager.Users
            .AsNoTracking()
            .Where(u => idSet.Contains(u.Id))
            .ToListAsync(cancellationToken);

        var list = new List<UserPublicProfileDto>(users.Count);
        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            var role = roles.FirstOrDefault() ?? u.Role;
            list.Add(new UserPublicProfileDto(u.Id, u.FirstName, u.LastName, role));
        }

        return list;
    }

    public async Task<UserProfileMeDto?> GetProfileByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return null;

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? user.Role;
        return new UserProfileMeDto(user.Email ?? user.UserName ?? "", user.FirstName, user.LastName, role);
    }

    public async Task UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        var first = (request.FirstName ?? "").Trim();
        var last = (request.LastName ?? "").Trim();
        if (first.Length == 0 || last.Length == 0)
            throw new ArgumentException("Ім'я та прізвище обов'язкові.");

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            throw new KeyNotFoundException("Користувача не знайдено.");

        user.FirstName = first;
        user.LastName = last;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }
    }
}
