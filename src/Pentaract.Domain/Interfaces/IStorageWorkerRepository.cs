using Pentaract.Domain.Entities;

namespace Pentaract.Domain.Interfaces;

public interface IStorageWorkerRepository
{
    Task<List<StorageWorker>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<List<StorageWorker>> GetByStorageIdAsync(Guid storageId, CancellationToken ct = default);
    Task<bool> HasWorkersForStorageAsync(Guid storageId, CancellationToken ct = default);
    Task AddAsync(StorageWorker worker, CancellationToken ct = default);
    Task<StorageWorker?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
