using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using User.BLL.DTO;
using User.BLL.Services.Interfaces;
using UserEntity = User.DAL.Entity.User;

namespace User.API.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public sealed class ProfileController : ControllerBase
{
    private const int MaxBatchIds = 100;
    private readonly IUserService _users;
    private readonly UserManager<UserEntity> _userManager;

    public ProfileController(IUserService users, UserManager<UserEntity> userManager)
    {
        _users = users;
        _userManager = userManager;
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(UserProfileMeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMe(CancellationToken ct)
    {
        var user = await ResolveCurrentUserAsync();
        if (user is null)
            return Unauthorized(new { message = "Не вдалося зіставити токен з обліковим записом. Спробуйте вийти й увійти знову." });

        var profile = await _users.GetProfileByIdAsync(user.Id, ct);
        if (profile is null)
            return Unauthorized(new { message = "Обліковий запис у базі не знайдено. Спробуйте вийти й увійти знову." });

        return Ok(profile);
    }

    [HttpPatch("me")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PatchMe([FromBody] UpdateProfileRequest request, CancellationToken ct)
    {
        var user = await ResolveCurrentUserAsync();
        if (user is null)
            return Unauthorized(new { message = "Не вдалося зіставити токен з обліковим записом. Спробуйте вийти й увійти знову." });

        try
        {
            await _users.UpdateProfileAsync(user.Id, request, ct);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException)
        {
            return Unauthorized(new { message = "Обліковий запис не знайдено." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("public-batch")]
    [ProducesResponseType(typeof(IReadOnlyList<UserPublicProfileDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PublicBatch([FromBody] BatchPublicProfilesRequest request, CancellationToken ct)
    {
        if (request.UserIds is null || request.UserIds.Count == 0)
            return Ok(Array.Empty<UserPublicProfileDto>());

        if (request.UserIds.Count > MaxBatchIds)
            return BadRequest($"Не більше {MaxBatchIds} ідентифікаторів.");

        var list = await _users.GetPublicProfilesByIdsAsync(request.UserIds, ct);
        return Ok(list);
    }

    private async Task<UserEntity?> ResolveCurrentUserAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is not null)
            return user;

        var email =
            User.FindFirstValue(JwtRegisteredClaimNames.Email)
            ?? User.FindFirstValue(ClaimTypes.Email);
        if (!string.IsNullOrWhiteSpace(email))
            return await _userManager.FindByEmailAsync(email);

        var sub = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(sub, out var id) && id != Guid.Empty)
            return await _userManager.FindByIdAsync(id.ToString());

        return null;
    }
}
