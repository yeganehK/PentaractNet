using Microsoft.EntityFrameworkCore;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Infrastructure.Persistence.Repositories;

public class ApiTokenRepository(PentaractDbContext db) : IApiTokenRepository
{
    public async Task<ApiToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default)
        => await db.ApiTokens.Include(t => t.User).FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

    public async Task<List<ApiToken>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await db.ApiTokens.Where(t => t.UserId == userId).OrderByDescending(t => t.CreatedAt).ToListAsync(ct);

    public async Task<ApiToken?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await db.ApiTokens.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task AddAsync(ApiToken token, CancellationToken ct = default)
        => await db.ApiTokens.AddAsync(token, ct);

    public Task UpdateAsync(ApiToken token, CancellationToken ct = default)
    {
        db.ApiTokens.Update(token);
        return Task.CompletedTask;
    }
}
