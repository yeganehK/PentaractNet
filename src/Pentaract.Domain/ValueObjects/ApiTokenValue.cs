using System.Security.Cryptography;
using System.Text;

namespace Pentaract.Domain.ValueObjects;

public sealed class ApiTokenValue
{
    public string TokenHash { get; }
    public string TokenPrefix { get; }

    private ApiTokenValue(string tokenHash, string tokenPrefix)
    {
        TokenHash = tokenHash;
        TokenPrefix = tokenPrefix;
    }

    /// <summary>
    /// Generates a new cryptographic token. Returns (value object, raw token string).
    /// The raw token is only available at creation time.
    /// </summary>
    public static (ApiTokenValue Value, string RawToken) Generate()
    {
        var tokenBytes = RandomNumberGenerator.GetBytes(32);
        var rawToken = $"ptk_{Convert.ToBase64String(tokenBytes).Replace("+", "-").Replace("/", "_").TrimEnd('=')}";
        var hash = ComputeHash(rawToken);
        var prefix = rawToken[..12]; // "ptk_" + 8 chars
        return (new ApiTokenValue(hash, prefix), rawToken);
    }

    public static ApiTokenValue FromRawToken(string rawToken)
    {
        var hash = ComputeHash(rawToken);
        var prefix = rawToken[..Math.Min(12, rawToken.Length)];
        return new ApiTokenValue(hash, prefix);
    }

    public static ApiTokenValue FromStored(string tokenHash, string tokenPrefix)
        => new(tokenHash, tokenPrefix);

    public static string ComputeHash(string rawToken)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
        return Convert.ToHexStringLower(bytes);
    }
}
