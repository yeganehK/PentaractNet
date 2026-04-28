using MediatR;
using Pentaract.Application.DTOs;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.StorageWorkers.Queries;

public record ListStorageWorkersQuery(Guid UserId) : IRequest<List<StorageWorkerDto>>;

public class ListStorageWorkersQueryHandler(
    IStorageWorkerRepository workerRepository) : IRequestHandler<ListStorageWorkersQuery, List<StorageWorkerDto>>
{
    public async Task<List<StorageWorkerDto>> Handle(ListStorageWorkersQuery request, CancellationToken cancellationToken)
    {
        var workers = await workerRepository.GetByUserIdAsync(request.UserId, cancellationToken);
        return workers.Select(w => new StorageWorkerDto(w.Id, w.Name, w.UserId, w.Token, w.StorageId)).ToList();
    }
}
