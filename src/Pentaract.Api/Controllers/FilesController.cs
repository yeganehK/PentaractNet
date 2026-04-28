using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pentaract.Api.Extensions;
using Pentaract.Application.Files.Commands;
using Pentaract.Application.Files.Queries;

namespace Pentaract.Api.Controllers;

[ApiController]
[Route("api/storages/{storageId:guid}/files")]
[Authorize]
public class FilesController(IMediator mediator) : ControllerBase
{
    [HttpGet("tree/{**path}")]
    public async Task<IActionResult> ListDirectory(Guid storageId, string? path, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var result = await mediator.Send(new ListDirectoryQuery(storageId, path ?? "", userId), ct);
        return Ok(result);
    }

    [HttpGet("download/{**path}")]
    public async Task<IActionResult> Download(Guid storageId, string path, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var result = await mediator.Send(new DownloadFileQuery(storageId, path, userId), ct);
        return File(result.Stream, "application/octet-stream", result.FileName);
    }

    [HttpGet("search/{**path}")]
    public async Task<IActionResult> Search(Guid storageId, string? path, [FromQuery(Name = "search_path")] string searchPath, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var result = await mediator.Send(new SearchFilesQuery(storageId, path ?? "", searchPath, userId), ct);
        return Ok(result);
    }

    [HttpPost("upload")]
    [RequestSizeLimit(long.MaxValue)]
    public async Task<IActionResult> Upload(Guid storageId, IFormFile file, [FromForm] string path, CancellationToken ct)
    {
        var userId = User.GetUserId();
        using var stream = file.OpenReadStream();
        var result = await mediator.Send(new UploadFileCommand(
            storageId, path, file.FileName, stream, file.Length, userId), ct);
        return Ok(result);
    }

    [HttpPost("upload_to")]
    [RequestSizeLimit(long.MaxValue)]
    public async Task<IActionResult> UploadTo(Guid storageId, IFormFile file, [FromForm] string path, CancellationToken ct)
    {
        var userId = User.GetUserId();
        using var stream = file.OpenReadStream();
        var result = await mediator.Send(new UploadFileToCommand(
            storageId, path, stream, file.Length, userId), ct);
        return Ok(result);
    }

    [HttpPost("create_folder")]
    public async Task<IActionResult> CreateFolder(Guid storageId, [FromBody] CreateFolderRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var result = await mediator.Send(new CreateFolderCommand(
            storageId, request.Path, request.FolderName, userId), ct);
        return Created("", result);
    }

    [HttpDelete("{**path}")]
    public async Task<IActionResult> Delete(Guid storageId, string path, CancellationToken ct)
    {
        var userId = User.GetUserId();
        await mediator.Send(new DeleteFileCommand(storageId, path, userId), ct);
        return NoContent();
    }
}

public record CreateFolderRequest(string Path, string FolderName);
