using Pentaract.Domain.ValueObjects;

namespace Pentaract.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private readonly List<ApiToken> _apiTokens = [];
    public IReadOnlyCollection<ApiToken> ApiTokens => _apiTokens.AsReadOnly();

    private User() { } // EF Core

    public static User Create(ValueObjects.Email email, HashedPassword hashedPassword)
    {
        return new User
        {
            Email = email.Value,
            PasswordHash = hashedPassword.Value,
            CreatedAt = DateTime.UtcNow
        };
    }

    public ApiToken AddApiToken(string name, DateTime? expiresAt)
    {
        var (tokenValue, rawToken) = ApiTokenValue.Generate();
        var token = ApiToken.Create(name, tokenValue, Id, expiresAt);
        _apiTokens.Add(token);
        return token;
    }
}
