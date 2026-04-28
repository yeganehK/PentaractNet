using MediatR;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Application.StorageWorkers.Queries;

public record HasStorageWorkersQuery(Guid StorageId) : IRequest<bool>;

public class HasStorageWorkersQueryHandler(
    IStorageWorkerRepository workerRepository) : IRequestHandler<HasStorageWorkersQuery, bool>
{
    public async Task<bool> Handle(HasStorageWorkersQuery request, CancellationToken cancellationToken)
    {
        return await workerRepository.HasWorkersForStorageAsync(request.StorageId, cancellationToken);
    }
}
