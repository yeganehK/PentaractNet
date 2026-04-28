using Microsoft.EntityFrameworkCore;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Infrastructure.Persistence.Repositories;

public class StorageFileRepository(PentaractDbContext db) : IStorageFileRepository
{
    public async Task<StorageFile?> GetByPathAsync(Guid storageId, string path, CancellationToken ct = default)
        => await db.Files.FirstOrDefaultAsync(f => f.StorageId == storageId && f.Path == path, ct);

    public async Task<List<StorageFile>> ListDirectoryAsync(Guid storageId, string directoryPath, CancellationToken ct = default)
    {
        // List immediate children at the given path
        // Files/folders whose path starts with directoryPath and has no additional '/' (except for folders ending with '/')
        var prefix = string.IsNullOrEmpty(directoryPath) ? "" : directoryPath;

        var allFiles = await db.Files
            .Where(f => f.StorageId == storageId && f.Path.StartsWith(prefix) && f.IsUploaded)
            .ToListAsync(ct);

        // Filter to immediate children only
        return allFiles.Where(f =>
        {
            var relativePath = f.Path[prefix.Length..];
            if (string.IsNullOrEmpty(relativePath)) return false;

            // For folders (ending with /), the relative path should be "name/"
            // For files, the relative path should be "name" (no slashes)
            var trimmed = relativePath.TrimEnd('/');
            return !trimmed.Contains('/');
        }).ToList();
    }

    public async Task<List<StorageFile>> SearchAsync(Guid storageId, string basePath, string searchPattern, CancellationToken ct = default)
    {
        var prefix = string.IsNullOrEmpty(basePath) ? "" : basePath;
        // Use simple LIKE pattern matching
        return await db.Files
            .Where(f => f.StorageId == storageId && f.Path.StartsWith(prefix) && f.IsUploaded
                && EF.Functions.ILike(f.Path, $"%{searchPattern}%"))
            .ToListAsync(ct);
    }

    public async Task<StorageFile?> GetByIdWithChunksAsync(Guid id, CancellationToken ct = default)
        => await db.Files.Include(f => f.Chunks.OrderBy(c => c.Position)).FirstOrDefaultAsync(f => f.Id == id, ct);

    public async Task AddAsync(StorageFile file, CancellationToken ct = default)
        => await db.Files.AddAsync(file, ct);

    public Task UpdateAsync(StorageFile file, CancellationToken ct = default)
    {
        db.Files.Update(file);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(StorageFile file, CancellationToken ct = default)
    {
        db.Files.Remove(file);
        return Task.CompletedTask;
    }

    public async Task DeleteByPathPrefixAsync(Guid storageId, string pathPrefix, CancellationToken ct = default)
    {
        var files = await db.Files
            .Where(f => f.StorageId == storageId && f.Path.StartsWith(pathPrefix))
            .ToListAsync(ct);
        db.Files.RemoveRange(files);
    }

    public async Task<(long FilesCount, long TotalSize)> GetStorageStatsAsync(Guid storageId, CancellationToken ct = default)
    {
        var stats = await db.Files
            .Where(f => f.StorageId == storageId && f.IsUploaded && !f.Path.EndsWith("/"))
            .GroupBy(_ => 1)
            .Select(g => new { Count = g.LongCount(), Size = g.Sum(f => f.Size) })
            .FirstOrDefaultAsync(ct);

        return stats is null ? (0, 0) : (stats.Count, stats.Size);
    }
}
