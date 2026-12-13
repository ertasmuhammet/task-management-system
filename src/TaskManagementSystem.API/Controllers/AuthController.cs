using Microsoft.AspNetCore.RateLimiting;
using TaskManagementSystem.API.RateLimiting;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Application.Features.Authentication.Commands.Login;
using TaskManagementSystem.Application.Features.Authentication.Commands.Logout;
using TaskManagementSystem.Application.Features.Authentication.Commands.Refresh;

namespace TaskManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ISender _sender;
    public AuthController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("login")]
    [EnableRateLimiting(RateLimitPolicies.Authentication)]
    public async Task<IActionResult> Login(LoginCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpPost("refresh")]
    [EnableRateLimiting(RateLimitPolicies.Authentication)]
    public async Task<IActionResult> Refresh(
    RefreshTokenCommand command,
    CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            command,
            cancellationToken);

        return StatusCode(
            StatusCodes.Status200OK,
            result);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
    LogoutCommand command,
    CancellationToken cancellationToken)
    {
        await _sender.Send(command, cancellationToken);

        return NoContent();
    }
}