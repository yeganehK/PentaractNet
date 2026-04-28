using Pentaract.Domain.Entities;

namespace Pentaract.Domain.Interfaces;

public interface IApiTokenRepository
{
    Task<ApiToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default);
    Task<List<ApiToken>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<ApiToken?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(ApiToken token, CancellationToken ct = default);
    Task UpdateAsync(ApiToken token, CancellationToken ct = default);
}
