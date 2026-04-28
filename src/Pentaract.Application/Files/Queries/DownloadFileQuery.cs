using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Enums;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.Files.Queries;

public record DownloadFileQuery(Guid StorageId, string Path, Guid UserId) : IRequest<DownloadFileResult>;

public class DownloadFileQueryHandler(
    IStorageAccessRepository accessRepository,
    IStorageFileRepository fileRepository,
    IStorageManagerChannel channel) : IRequestHandler<DownloadFileQuery, DownloadFileResult>
{
    public async Task<DownloadFileResult> Handle(DownloadFileQuery request, CancellationToken cancellationToken)
    {
        if (!await accessRepository.HasAccessAsync(request.UserId, request.StorageId, AccessType.Read, cancellationToken))
            throw new ForbiddenException();

        var path = request.Path.TrimStart('/');
        var file = await fileRepository.GetByPathAsync(request.StorageId, path, cancellationToken)
            ?? throw new NotFoundException("File", path);

        if (!file.IsUploaded)
            throw new BadRequestException("File is still being uploaded.");

        if (file.IsFolder)
            throw new BadRequestException("Cannot download a folder.");

        var completion = new TaskCompletionSource<Stream>();
        await channel.EnqueueDownloadAsync(new DownloadTask(file.Id, completion), cancellationToken);

        var stream = await completion.Task;
        var fileName = System.IO.Path.GetFileName(file.Path);

        return new DownloadFileResult(stream, fileName, file.Size);
    }
}
