using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pentaract.Application.Users.Commands;

namespace Pentaract.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateUserCommand(request.Email, request.Password), ct);
        return Created($"/api/users/{result.Id}", result);
    }
}

public record CreateUserRequest(string Email, string Password);
