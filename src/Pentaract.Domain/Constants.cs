namespace Pentaract.Domain;

public static class Constants
{
    /// <summary>Maximum chunk size: 20 MB</summary>
    public const int ChunkSize = 20 * 1024 * 1024;

    /// <summary>Telegram rate limit: 18 requests per minute per bot</summary>
    public const int TelegramRpmLimit = 18;

    /// <summary>Sliding window duration for rate limiting</summary>
    public static readonly TimeSpan RateLimitWindow = TimeSpan.FromMinutes(1);
}
