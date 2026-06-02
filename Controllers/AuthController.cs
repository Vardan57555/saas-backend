using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReviroBackend.Application.DTOs.Auth;
using ReviroBackend.Application.Interfaces;

namespace ReviroBackend.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private const string NameIdentifierClaim = System.Security.Claims.ClaimTypes.NameIdentifier;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        return result.Success ? Ok(result) : Unauthorized(result);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponseDto>> RefreshToken([FromBody] RefreshTokenDto dto)
    {
        var result = await _authService.RefreshTokenAsync(dto);
        return result.Success ? Ok(result) : Unauthorized(result);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<ActionResult> Logout()
    {
        var userId = User.FindFirst(NameIdentifierClaim)?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return BadRequest("Invalid user token");
        }

        await _authService.LogoutAsync(userId);
        return Ok(new { message = "Logged out successfully" });
    }

    [HttpPost("validate")]
    [Authorize]
    public ActionResult ValidateToken()
    {
        var userId = User.FindFirst(NameIdentifierClaim)?.Value;

        return string.IsNullOrEmpty(userId) ? Unauthorized() : Ok(new { valid = true, userId });
    }
}
