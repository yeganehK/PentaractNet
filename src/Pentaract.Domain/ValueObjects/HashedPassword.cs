namespace Pentaract.Domain.ValueObjects;

public sealed class HashedPassword
{
    public string Value { get; }

    private HashedPassword(string value) => Value = value;

    public static HashedPassword FromHash(string hash) => new(hash);

    public override string ToString() => "***";
}
