using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pentaract.Api.Extensions;
using Pentaract.Application.Access.Commands;
using Pentaract.Application.Access.Queries;
using Pentaract.Application.Storages.Commands;
using Pentaract.Application.Storages.Queries;
using Pentaract.Domain.Enums;

namespace Pentaract.Api.Controllers;

[ApiController]
[Route("api/storages")]
[Authorize]
public class StoragesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var userId = User.GetUserId();
        var result = await mediator.Send(new ListStoragesQuery(userId), ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStorageRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var result = await mediator.Send(new CreateStorageCommand(request.Name, request.ChatId, userId), ct);
        return Created($"/api/storages/{result.Id}", result);
    }

    [HttpGet("{storageId:guid}")]
    public async Task<IActionResult> Get(Guid storageId, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var result = await mediator.Send(new GetStorageQuery(storageId, userId), ct);
        return Ok(result);
    }

    [HttpDelete("{storageId:guid}")]
    public async Task<IActionResult> Delete(Guid storageId, CancellationToken ct)
    {
        var userId = User.GetUserId();
        await mediator.Send(new DeleteStorageCommand(storageId, userId), ct);
        return NoContent();
    }

    // Access management
    [HttpGet("{storageId:guid}/access")]
    public async Task<IActionResult> ListAccess(Guid storageId, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var result = await mediator.Send(new ListUsersWithAccessQuery(storageId, userId), ct);
        return Ok(result);
    }

    [HttpPost("{storageId:guid}/access")]
    public async Task<IActionResult> GrantAccess(Guid storageId, [FromBody] GrantAccessRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var accessType = request.AccessType switch
        {
            "r" => AccessType.Read,
            "w" => AccessType.Write,
            "a" => AccessType.Admin,
            _ => throw new ArgumentException($"Invalid access type: {request.AccessType}")
        };
        var result = await mediator.Send(new GrantAccessCommand(storageId, request.UserEmail, accessType, userId), ct);
        return Ok(result);
    }

    [HttpDelete("{storageId:guid}/access")]
    public async Task<IActionResult> RevokeAccess(Guid storageId, [FromBody] RevokeAccessRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId();
        await mediator.Send(new RevokeAccessCommand(storageId, request.UserId, userId), ct);
        return NoContent();
    }
}

public record CreateStorageRequest(string Name, long ChatId);
public record GrantAccessRequest(string UserEmail, string AccessType);
public record RevokeAccessRequest(Guid UserId);
