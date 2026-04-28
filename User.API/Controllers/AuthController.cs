using Duende.IdentityServer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using User.API.Services;
using User.BLL.DTO;
using User.BLL.Services.Interfaces;

namespace User.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly TokenService _tokenService;

    public AuthController(IUserService userService, TokenService tokenService)
    {
        _userService = userService;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _userService.RegisterAsync(request, cancellationToken);
            return CreatedAtAction(nameof(Register), null);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var token = await _tokenService.RequestPasswordTokenAsync(request.Email, request.Password, cancellationToken);

        if (token is null)
            return Unauthorized("Invalid credentials.");

        return Ok(new LoginResponse
        {
            Token = token.access_token,
            ExpiresAt = DateTime.UtcNow.AddSeconds(token.expires_in)
        });
    }

    [Authorize(Policy = IdentityServerConstants.LocalApi.PolicyName)]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok("Token works");
    }
}
