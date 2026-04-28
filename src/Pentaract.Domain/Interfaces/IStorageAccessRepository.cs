using Pentaract.Domain.Entities;
using Pentaract.Domain.Enums;

namespace Pentaract.Domain.Interfaces;

public interface IStorageAccessRepository
{
    Task<StorageAccess?> GetAsync(Guid userId, Guid storageId, CancellationToken ct = default);
    Task<List<StorageAccess>> GetByStorageIdAsync(Guid storageId, CancellationToken ct = default);
    Task AddAsync(StorageAccess access, CancellationToken ct = default);
    Task UpdateAsync(StorageAccess access, CancellationToken ct = default);
    Task DeleteAsync(StorageAccess access, CancellationToken ct = default);
    Task<bool> HasAccessAsync(Guid userId, Guid storageId, AccessType minimumAccess, CancellationToken ct = default);
}
