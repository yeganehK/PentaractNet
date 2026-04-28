namespace Pentaract.Domain.Entities;

public class Storage : BaseEntity
{
    public string Name { get; private set; } = null!;
    public long ChatId { get; private set; }

    private readonly List<StorageAccess> _accessList = [];
    public IReadOnlyCollection<StorageAccess> AccessList => _accessList.AsReadOnly();

    private readonly List<StorageWorker> _workers = [];
    public IReadOnlyCollection<StorageWorker> Workers => _workers.AsReadOnly();

    private Storage() { } // EF Core

    public static Storage Create(string name, ValueObjects.ChatId chatId, Guid creatorUserId)
    {
        var storage = new Storage
        {
            Name = name,
            ChatId = chatId.Value
        };

        // Creator auto-gets Admin access
        storage._accessList.Add(StorageAccess.Create(creatorUserId, storage.Id, Enums.AccessType.Admin));

        return storage;
    }
}
