namespace Pentaract.Domain.Entities;

public class StorageFile : BaseEntity
{
    public string Path { get; private set; } = null!;
    public long Size { get; private set; }
    public Guid StorageId { get; private set; }
    public bool IsUploaded { get; private set; }

    public Storage Storage { get; private set; } = null!;

    private readonly List<FileChunk> _chunks = [];
    public IReadOnlyCollection<FileChunk> Chunks => _chunks.AsReadOnly();

    private StorageFile() { } // EF Core

    public static StorageFile Create(string path, long size, Guid storageId)
    {
        return new StorageFile
        {
            Path = path,
            Size = size,
            StorageId = storageId,
            IsUploaded = false
        };
    }

    public static StorageFile CreateFolder(string path, Guid storageId)
    {
        return new StorageFile
        {
            Path = path.EndsWith('/') ? path : path + "/",
            Size = 0,
            StorageId = storageId,
            IsUploaded = true
        };
    }

    public void MarkUploaded()
    {
        IsUploaded = true;
    }

    public void AddChunk(string telegramFileId, short position)
    {
        _chunks.Add(FileChunk.Create(Id, telegramFileId, position));
    }

    public bool IsFolder => Path.EndsWith('/');
}
