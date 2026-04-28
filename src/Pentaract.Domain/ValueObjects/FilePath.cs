namespace Pentaract.Domain.ValueObjects;

public sealed class FilePath : IEquatable<FilePath>
{
    public string Value { get; }

    private FilePath(string value) => Value = value;

    public static FilePath Create(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("File path cannot be empty.");

        // No leading slash
        path = path.TrimStart('/');

        // No double slashes
        if (path.Contains("//"))
            throw new ArgumentException("File path cannot contain double slashes.");

        return new FilePath(path);
    }

    public static FilePath FromTrusted(string path) => new(path);

    public bool IsFolder => Value.EndsWith('/');

    public string GetParentPath()
    {
        if (string.IsNullOrEmpty(Value)) return string.Empty;
        var trimmed = Value.TrimEnd('/');
        var lastSlash = trimmed.LastIndexOf('/');
        return lastSlash < 0 ? string.Empty : trimmed[..(lastSlash + 1)];
    }

    public override string ToString() => Value;
    public override int GetHashCode() => Value.GetHashCode();
    public override bool Equals(object? obj) => obj is FilePath other && Equals(other);
    public bool Equals(FilePath? other) => other is not null && Value == other.Value;
}
