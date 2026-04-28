using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pentaract.Api.Extensions;
using Pentaract.Application.StorageWorkers.Commands;
using Pentaract.Application.StorageWorkers.Queries;

namespace Pentaract.Api.Controllers;

[ApiController]
[Route("api/storage_workers")]
[Authorize]
public class StorageWorkersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var userId = User.GetUserId();
        var result = await mediator.Send(new ListStorageWorkersQuery(userId), ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStorageWorkerRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var result = await mediator.Send(new CreateStorageWorkerCommand(
            request.Name, request.Token, request.StorageId, userId), ct);
        return Created($"/api/storage_workers/{result.Id}", result);
    }

    [HttpGet("has_workers")]
    public async Task<IActionResult> HasWorkers([FromQuery(Name = "storage_id")] Guid storageId, CancellationToken ct)
    {
        var result = await mediator.Send(new HasStorageWorkersQuery(storageId), ct);
        return Ok(new { has_workers = result });
    }
}

public record CreateStorageWorkerRequest(string Name, string Token, Guid? StorageId);
