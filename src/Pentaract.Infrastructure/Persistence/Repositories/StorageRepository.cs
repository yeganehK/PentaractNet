using Microsoft.EntityFrameworkCore;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Infrastructure.Persistence.Repositories;

public class StorageRepository(PentaractDbContext db) : IStorageRepository
{
    public async Task<Storage?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await db.Storages.FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<List<Storage>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await db.Storages
            .Where(s => db.Access.Any(a => a.StorageId == s.Id && a.UserId == userId))
            .ToListAsync(ct);

    public async Task AddAsync(Storage storage, CancellationToken ct = default)
        => await db.Storages.AddAsync(storage, ct);

    public Task DeleteAsync(Storage storage, CancellationToken ct = default)
    {
        db.Storages.Remove(storage);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsByChatIdAsync(long chatId, CancellationToken ct = default)
        => await db.Storages.AnyAsync(s => s.ChatId == chatId, ct);
}
