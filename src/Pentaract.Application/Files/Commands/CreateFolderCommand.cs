using FluentValidation;
using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Enums;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.Files.Commands;

public record CreateFolderCommand(Guid StorageId, string Path, string FolderName, Guid UserId) : IRequest<FileDto>;

public class CreateFolderCommandValidator : AbstractValidator<CreateFolderCommand>
{
    public CreateFolderCommandValidator()
    {
        RuleFor(x => x.FolderName).NotEmpty();
    }
}

public class CreateFolderCommandHandler(
    IStorageAccessRepository accessRepository,
    IStorageFileRepository fileRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateFolderCommand, FileDto>
{
    public async Task<FileDto> Handle(CreateFolderCommand request, CancellationToken cancellationToken)
    {
        if (!await accessRepository.HasAccessAsync(request.UserId, request.StorageId, AccessType.Write, cancellationToken))
            throw new ForbiddenException("Write access required.");

        var basePath = string.IsNullOrEmpty(request.Path) ? "" : request.Path.TrimStart('/');
        var folderPath = string.IsNullOrEmpty(basePath)
            ? $"{request.FolderName}/"
            : $"{basePath.TrimEnd('/')}/{request.FolderName}/";

        var existing = await fileRepository.GetByPathAsync(request.StorageId, folderPath, cancellationToken);
        if (existing is not null)
            throw new ConflictException($"Folder '{folderPath}' already exists.");

        var folder = StorageFile.CreateFolder(folderPath, request.StorageId);
        await fileRepository.AddAsync(folder, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new FileDto(folder.Id, folder.Path, request.FolderName, 0, true, true);
    }
}
