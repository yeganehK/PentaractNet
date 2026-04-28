using MediatR;
using Pentaract.Domain.Enums;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.Access.Commands;

public record RevokeAccessCommand(Guid StorageId, Guid TargetUserId, Guid RequestingUserId) : IRequest;

public class RevokeAccessCommandHandler(
    IStorageAccessRepository accessRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<RevokeAccessCommand>
{
    public async Task Handle(RevokeAccessCommand request, CancellationToken cancellationToken)
    {
        if (!await accessRepository.HasAccessAsync(request.RequestingUserId, request.StorageId, AccessType.Admin, cancellationToken))
            throw new ForbiddenException("Only admins can manage access.");

        if (request.TargetUserId == request.RequestingUserId)
            throw new BadRequestException("Cannot revoke your own access.");

        var access = await accessRepository.GetAsync(request.TargetUserId, request.StorageId, cancellationToken)
            ?? throw new NotFoundException("Access", request.TargetUserId);

        await accessRepository.DeleteAsync(access, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
