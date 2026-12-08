using Microsoft.AspNetCore.Mvc;
using SatelliteScheduler.Api.Dtos;
using SatelliteScheduler.Api.Services.Interfaces;

namespace SatelliteScheduler.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService service) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request) =>
        await service.RegisterAsync(request)
            ? StatusCode(201)
            : Conflict(new { error = "Username is already taken." });
    
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var result = await service.LoginAsync(request);
        return result is null
            ? Unauthorized(new { error = "Invalid username or password." })
            : Ok(result);
    }
}