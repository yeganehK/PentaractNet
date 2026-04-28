using MediatR;
using Pentaract.Domain.Enums;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.Storages.Commands;

public record DeleteStorageCommand(Guid StorageId, Guid UserId) : IRequest;

public class DeleteStorageCommandHandler(
    IStorageRepository storageRepository,
    IStorageAccessRepository accessRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteStorageCommand>
{
    public async Task Handle(DeleteStorageCommand request, CancellationToken cancellationToken)
    {
        var storage = await storageRepository.GetByIdAsync(request.StorageId, cancellationToken)
            ?? throw new NotFoundException("Storage", request.StorageId);

        if (!await accessRepository.HasAccessAsync(request.UserId, request.StorageId, AccessType.Admin, cancellationToken))
            throw new ForbiddenException("Only admins can delete storages.");

        await storageRepository.DeleteAsync(storage, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
