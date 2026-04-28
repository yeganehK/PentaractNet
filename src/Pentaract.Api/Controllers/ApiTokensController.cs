using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pentaract.Api.Extensions;
using Pentaract.Application.ApiTokens.Commands;
using Pentaract.Application.ApiTokens.Queries;

namespace Pentaract.Api.Controllers;

[ApiController]
[Route("api/tokens")]
[Authorize]
public class ApiTokensController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var userId = User.GetUserId();
        var result = await mediator.Send(new ListApiTokensQuery(userId), ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateApiTokenRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var result = await mediator.Send(new CreateApiTokenCommand(request.Name, request.ExpiresAt, userId), ct);
        return Created($"/api/tokens/{result.Id}", result);
    }

    [HttpDelete("{tokenId:guid}")]
    public async Task<IActionResult> Revoke(Guid tokenId, CancellationToken ct)
    {
        var userId = User.GetUserId();
        await mediator.Send(new RevokeApiTokenCommand(tokenId, userId), ct);
        return NoContent();
    }
}

public record CreateApiTokenRequest(string Name, DateTime? ExpiresAt);
