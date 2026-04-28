using Pentaract.Domain.Entities;

namespace Pentaract.Domain.Interfaces;

public interface IStorageFileRepository
{
    Task<StorageFile?> GetByPathAsync(Guid storageId, string path, CancellationToken ct = default);
    Task<List<StorageFile>> ListDirectoryAsync(Guid storageId, string directoryPath, CancellationToken ct = default);
    Task<List<StorageFile>> SearchAsync(Guid storageId, string basePath, string searchPattern, CancellationToken ct = default);
    Task<StorageFile?> GetByIdWithChunksAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(StorageFile file, CancellationToken ct = default);
    Task UpdateAsync(StorageFile file, CancellationToken ct = default);
    Task DeleteAsync(StorageFile file, CancellationToken ct = default);
    Task DeleteByPathPrefixAsync(Guid storageId, string pathPrefix, CancellationToken ct = default);
    Task<(long FilesCount, long TotalSize)> GetStorageStatsAsync(Guid storageId, CancellationToken ct = default);
}
