using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Enums;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.Access.Queries;

public record ListUsersWithAccessQuery(Guid StorageId, Guid RequestingUserId) : IRequest<List<AccessDto>>;

public class ListUsersWithAccessQueryHandler(
    IStorageAccessRepository accessRepository) : IRequestHandler<ListUsersWithAccessQuery, List<AccessDto>>
{
    public async Task<List<AccessDto>> Handle(ListUsersWithAccessQuery request, CancellationToken cancellationToken)
    {
        if (!await accessRepository.HasAccessAsync(request.RequestingUserId, request.StorageId, AccessType.Read, cancellationToken))
            throw new ForbiddenException();

        var accessList = await accessRepository.GetByStorageIdAsync(request.StorageId, cancellationToken);
        return accessList.Select(a => new AccessDto(a.Id, a.UserId, a.User.Email, a.StorageId, a.AccessType)).ToList();
    }
}
