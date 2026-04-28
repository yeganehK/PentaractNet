using Microsoft.EntityFrameworkCore;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Enums;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Infrastructure.Persistence.Repositories;

public class StorageAccessRepository(PentaractDbContext db) : IStorageAccessRepository
{
    public async Task<StorageAccess?> GetAsync(Guid userId, Guid storageId, CancellationToken ct = default)
        => await db.Access.FirstOrDefaultAsync(a => a.UserId == userId && a.StorageId == storageId, ct);

    public async Task<List<StorageAccess>> GetByStorageIdAsync(Guid storageId, CancellationToken ct = default)
        => await db.Access.Include(a => a.User).Where(a => a.StorageId == storageId).ToListAsync(ct);

    public async Task AddAsync(StorageAccess access, CancellationToken ct = default)
        => await db.Access.AddAsync(access, ct);

    public Task UpdateAsync(StorageAccess access, CancellationToken ct = default)
    {
        db.Access.Update(access);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(StorageAccess access, CancellationToken ct = default)
    {
        db.Access.Remove(access);
        return Task.CompletedTask;
    }

    public async Task<bool> HasAccessAsync(Guid userId, Guid storageId, AccessType minimumAccess, CancellationToken ct = default)
    {
        var access = await db.Access.FirstOrDefaultAsync(
            a => a.UserId == userId && a.StorageId == storageId, ct);

        if (access is null) return false;

        return minimumAccess switch
        {
            AccessType.Read => true, // Any access level grants read
            AccessType.Write => access.AccessType is AccessType.Write or AccessType.Admin,
            AccessType.Admin => access.AccessType is AccessType.Admin,
            _ => false
        };
    }
}
