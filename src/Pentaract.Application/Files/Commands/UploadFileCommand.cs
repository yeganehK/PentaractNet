using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Enums;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.Files.Commands;

public record UploadFileCommand(
    Guid StorageId,
    string Path,
    string FileName,
    Stream FileStream,
    long FileSize,
    Guid UserId) : IRequest<FileDto>;

public class UploadFileCommandHandler(
    IStorageAccessRepository accessRepository,
    IStorageWorkerRepository workerRepository,
    IStorageFileRepository fileRepository,
    IStorageManagerChannel channel,
    IUnitOfWork unitOfWork) : IRequestHandler<UploadFileCommand, FileDto>
{
    public async Task<FileDto> Handle(UploadFileCommand request, CancellationToken cancellationToken)
    {
        if (!await accessRepository.HasAccessAsync(request.UserId, request.StorageId, AccessType.Write, cancellationToken))
            throw new ForbiddenException("Write access required.");

        if (!await workerRepository.HasWorkersForStorageAsync(request.StorageId, cancellationToken))
            throw new BadRequestException("No storage workers assigned to this storage.");

        // Build the full path
        var fullPath = string.IsNullOrEmpty(request.Path)
            ? request.FileName
            : $"{request.Path.TrimEnd('/')}/{request.FileName}";

        // Remove leading slash
        fullPath = fullPath.TrimStart('/');

        // Check if file already exists
        var existing = await fileRepository.GetByPathAsync(request.StorageId, fullPath, cancellationToken);
        if (existing is not null)
            throw new ConflictException($"File '{fullPath}' already exists.");

        var file = StorageFile.Create(fullPath, request.FileSize, request.StorageId);
        await fileRepository.AddAsync(file, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Enqueue upload task
        var completion = new TaskCompletionSource<bool>();
        await channel.EnqueueUploadAsync(new UploadTask(
            file.Id, request.StorageId, request.FileStream, request.FileName, request.FileSize, completion), cancellationToken);

        // Wait for upload to complete
        await completion.Task;

        return new FileDto(file.Id, file.Path, request.FileName, file.Size, false, true);
    }
}
