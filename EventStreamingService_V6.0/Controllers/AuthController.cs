using EventStreamingService_V6._0.Dtos;
using EventStreamingService_V6._0.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventStreamingService_V6._0.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] DTOS.LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Invalid request", errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }

        var token = await _authService.Login(request.Username, request.Password);

        if (token == null)
        {
            return Unauthorized(new { message = "Invalid username or password" });
        }

        return Ok(new DTOS.LoginResponse { Token = token });
    }
}
