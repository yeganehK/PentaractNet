using Pentaract.Domain.ValueObjects;

namespace Pentaract.Domain.Entities;

public class ApiToken : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string TokenHash { get; private set; } = null!;
    public string TokenPrefix { get; private set; } = null!;
    public Guid UserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    public User User { get; private set; } = null!;

    private ApiToken() { } // EF Core

    public static ApiToken Create(string name, ApiTokenValue tokenValue, Guid userId, DateTime? expiresAt)
    {
        return new ApiToken
        {
            Name = name,
            TokenHash = tokenValue.TokenHash,
            TokenPrefix = tokenValue.TokenPrefix,
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt
        };
    }

    public bool IsValid => RevokedAt is null && (ExpiresAt is null || ExpiresAt > DateTime.UtcNow);

    public void Revoke()
    {
        RevokedAt = DateTime.UtcNow;
    }
}
