using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Enums;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.Files.Commands;

public record UploadFileToCommand(
    Guid StorageId,
    string TargetPath,
    Stream FileStream,
    long FileSize,
    Guid UserId) : IRequest<FileDto>;

public class UploadFileToCommandHandler(
    IStorageAccessRepository accessRepository,
    IStorageWorkerRepository workerRepository,
    IStorageFileRepository fileRepository,
    IStorageManagerChannel channel,
    IUnitOfWork unitOfWork) : IRequestHandler<UploadFileToCommand, FileDto>
{
    public async Task<FileDto> Handle(UploadFileToCommand request, CancellationToken cancellationToken)
    {
        if (!await accessRepository.HasAccessAsync(request.UserId, request.StorageId, AccessType.Write, cancellationToken))
            throw new ForbiddenException("Write access required.");

        if (!await workerRepository.HasWorkersForStorageAsync(request.StorageId, cancellationToken))
            throw new BadRequestException("No storage workers assigned to this storage.");

        var targetPath = request.TargetPath.TrimStart('/');

        var existing = await fileRepository.GetByPathAsync(request.StorageId, targetPath, cancellationToken);
        if (existing is not null)
            throw new ConflictException($"File '{targetPath}' already exists.");

        var fileName = System.IO.Path.GetFileName(targetPath);
        var file = StorageFile.Create(targetPath, request.FileSize, request.StorageId);
        await fileRepository.AddAsync(file, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var completion = new TaskCompletionSource<bool>();
        await channel.EnqueueUploadAsync(new UploadTask(
            file.Id, request.StorageId, request.FileStream, fileName, request.FileSize, completion), cancellationToken);

        await completion.Task;

        return new FileDto(file.Id, file.Path, fileName, file.Size, false, true);
    }
}
