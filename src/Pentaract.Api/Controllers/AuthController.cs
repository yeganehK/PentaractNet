using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pentaract.Application.Auth.Commands;

namespace Pentaract.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new LoginCommand(request.Email, request.Password), ct);
        return Ok(result);
    }
}

public record LoginRequest(string Email, string Password);
