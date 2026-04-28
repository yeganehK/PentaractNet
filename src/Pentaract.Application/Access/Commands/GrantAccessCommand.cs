using FluentValidation;
using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Enums;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.Access.Commands;

public record GrantAccessCommand(Guid StorageId, string UserEmail, AccessType AccessType, Guid RequestingUserId) : IRequest<AccessDto>;

public class GrantAccessCommandValidator : AbstractValidator<GrantAccessCommand>
{
    public GrantAccessCommandValidator()
    {
        RuleFor(x => x.UserEmail).NotEmpty().EmailAddress();
        RuleFor(x => x.AccessType).IsInEnum();
    }
}

public class GrantAccessCommandHandler(
    IStorageAccessRepository accessRepository,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<GrantAccessCommand, AccessDto>
{
    public async Task<AccessDto> Handle(GrantAccessCommand request, CancellationToken cancellationToken)
    {
        // Check requesting user has admin access
        if (!await accessRepository.HasAccessAsync(request.RequestingUserId, request.StorageId, AccessType.Admin, cancellationToken))
            throw new ForbiddenException("Only admins can manage access.");

        var targetUser = await userRepository.GetByEmailAsync(request.UserEmail.ToLowerInvariant(), cancellationToken)
            ?? throw new NotFoundException("User", request.UserEmail);

        // Cannot modify own access
        if (targetUser.Id == request.RequestingUserId)
            throw new BadRequestException("Cannot modify your own access level.");

        var existing = await accessRepository.GetAsync(targetUser.Id, request.StorageId, cancellationToken);

        if (existing is not null)
        {
            existing.UpdateAccessType(request.AccessType);
            await accessRepository.UpdateAsync(existing, cancellationToken);
        }
        else
        {
            existing = StorageAccess.Create(targetUser.Id, request.StorageId, request.AccessType);
            await accessRepository.AddAsync(existing, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AccessDto(existing.Id, targetUser.Id, targetUser.Email, request.StorageId, existing.AccessType);
    }
}
