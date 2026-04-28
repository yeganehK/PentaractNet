namespace Pentaract.Domain.Entities;

public class FileChunk : BaseEntity
{
    public Guid FileId { get; private set; }
    public string TelegramFileId { get; private set; } = null!;
    public short Position { get; private set; }

    public StorageFile File { get; private set; } = null!;

    private FileChunk() { } // EF Core

    public static FileChunk Create(Guid fileId, string telegramFileId, short position)
    {
        return new FileChunk
        {
            FileId = fileId,
            TelegramFileId = telegramFileId,
            Position = position
        };
    }
}
