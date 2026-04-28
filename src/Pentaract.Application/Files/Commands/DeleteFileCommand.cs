using MediatR;
using Pentaract.Domain.Enums;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.Files.Commands;

public record DeleteFileCommand(Guid StorageId, string Path, Guid UserId) : IRequest;

public class DeleteFileCommandHandler(
    IStorageAccessRepository accessRepository,
    IStorageFileRepository fileRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteFileCommand>
{
    public async Task Handle(DeleteFileCommand request, CancellationToken cancellationToken)
    {
        if (!await accessRepository.HasAccessAsync(request.UserId, request.StorageId, AccessType.Write, cancellationToken))
            throw new ForbiddenException("Write access required.");

        var path = request.Path.TrimStart('/');

        // Check if it's a folder (delete recursively)
        if (path.EndsWith('/'))
        {
            await fileRepository.DeleteByPathPrefixAsync(request.StorageId, path, cancellationToken);
        }
        else
        {
            var file = await fileRepository.GetByPathAsync(request.StorageId, path, cancellationToken)
                ?? throw new NotFoundException("File", path);
            await fileRepository.DeleteAsync(file, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
