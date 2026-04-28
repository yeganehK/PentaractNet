using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Enums;
using Pentaract.Domain.Exceptions;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.Storages.Queries;

public record GetStorageQuery(Guid StorageId, Guid UserId) : IRequest<StorageDetailDto>;

public class GetStorageQueryHandler(
    IStorageRepository storageRepository,
    IStorageAccessRepository accessRepository,
    IStorageFileRepository fileRepository) : IRequestHandler<GetStorageQuery, StorageDetailDto>
{
    public async Task<StorageDetailDto> Handle(GetStorageQuery request, CancellationToken cancellationToken)
    {
        var storage = await storageRepository.GetByIdAsync(request.StorageId, cancellationToken)
            ?? throw new NotFoundException("Storage", request.StorageId);

        if (!await accessRepository.HasAccessAsync(request.UserId, request.StorageId, AccessType.Read, cancellationToken))
            throw new ForbiddenException();

        var (count, size) = await fileRepository.GetStorageStatsAsync(storage.Id, cancellationToken);
        return new StorageDetailDto(storage.Id, storage.Name, storage.ChatId, count, size);
    }
}
