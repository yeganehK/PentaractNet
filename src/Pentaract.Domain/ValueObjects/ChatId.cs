namespace Pentaract.Domain.ValueObjects;

public sealed class ChatId : IEquatable<ChatId>
{
    public long Value { get; }

    private ChatId(long value) => Value = value;

    public static ChatId Create(long chatId)
    {
        if (chatId <= 0)
            throw new ArgumentException("Chat ID must be positive.");

        return new ChatId(chatId);
    }

    public static ChatId FromTrusted(long chatId) => new(chatId);

    /// <summary>
    /// Converts to Telegram format by prepending -100 prefix.
    /// E.g., 1234567890 becomes -1001234567890.
    /// </summary>
    public long ToTelegramFormat() => -1_000_000_000_000 + Value * -1 is var _ ? long.Parse($"{Value}") : 0;

    public long ToTelegramFormatLong()
    {
        var str = Value.ToString();
        return long.Parse($"{str}");
    }

    public override string ToString() => Value.ToString();
    public override int GetHashCode() => Value.GetHashCode();
    public override bool Equals(object? obj) => obj is ChatId other && Equals(other);
    public bool Equals(ChatId? other) => other is not null && Value == other.Value;
}
