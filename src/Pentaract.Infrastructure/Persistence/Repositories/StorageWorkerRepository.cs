using Microsoft.EntityFrameworkCore;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Infrastructure.Persistence.Repositories;

public class StorageWorkerRepository(PentaractDbContext db) : IStorageWorkerRepository
{
    public async Task<List<StorageWorker>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await db.StorageWorkers.Where(w => w.UserId == userId).ToListAsync(ct);

    public async Task<List<StorageWorker>> GetByStorageIdAsync(Guid storageId, CancellationToken ct = default)
        => await db.StorageWorkers
            .Include(w => w.Usages)
            .Where(w => w.StorageId == storageId)
            .ToListAsync(ct);

    public async Task<bool> HasWorkersForStorageAsync(Guid storageId, CancellationToken ct = default)
        => await db.StorageWorkers.AnyAsync(w => w.StorageId == storageId, ct);

    public async Task AddAsync(StorageWorker worker, CancellationToken ct = default)
        => await db.StorageWorkers.AddAsync(worker, ct);

    public async Task<StorageWorker?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await db.StorageWorkers.FirstOrDefaultAsync(w => w.Id == id, ct);
}
