using JobFlow.Application.Constansts;
using JobFlow.Application.DTOs;
using JobFlow.Application.Interfaces.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobFlow.WebApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequest request) =>
        ToResult(await authService.RegisterAsync(request));

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request) =>
        ToResult(await authService.LoginAsync(request));

    [HttpGet("profile")]
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var userId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrEmpty(userId))
            return ToResult(ApiResponse.Fail(401, "Unauthorized"));

        return ToResult(await authService.GetProfileAsync(userId));
    }

    [HttpGet("admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public IActionResult AdminOnly() =>
        ToResult(ApiResponse.Ok("Welcome, admin"));

    // Makes the HTTP status match ApiResponse.StatusCode
    private IActionResult ToResult(ApiResponse response) =>
        StatusCode(response.StatusCode, response);
}