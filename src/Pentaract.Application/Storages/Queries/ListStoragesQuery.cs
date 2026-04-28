using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.Storages.Queries;

public record ListStoragesQuery(Guid UserId) : IRequest<List<StorageDto>>;

public class ListStoragesQueryHandler(
    IStorageRepository storageRepository,
    IStorageFileRepository fileRepository) : IRequestHandler<ListStoragesQuery, List<StorageDto>>
{
    public async Task<List<StorageDto>> Handle(ListStoragesQuery request, CancellationToken cancellationToken)
    {
        var storages = await storageRepository.GetByUserIdAsync(request.UserId, cancellationToken);
        var result = new List<StorageDto>();

        foreach (var s in storages)
        {
            var (count, size) = await fileRepository.GetStorageStatsAsync(s.Id, cancellationToken);
            result.Add(new StorageDto(s.Id, s.Name, s.ChatId, count, size));
        }

        return result;
    }
}
