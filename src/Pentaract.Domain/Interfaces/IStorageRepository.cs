using Pentaract.Domain.Entities;

namespace Pentaract.Domain.Interfaces;

public interface IStorageRepository
{
    Task<Storage?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Storage>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(Storage storage, CancellationToken ct = default);
    Task DeleteAsync(Storage storage, CancellationToken ct = default);
    Task<bool> ExistsByChatIdAsync(long chatId, CancellationToken ct = default);
}
