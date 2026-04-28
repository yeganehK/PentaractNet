namespace Pentaract.Domain.Entities;

public class StorageWorker : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string Token { get; private set; } = null!;
    public Guid UserId { get; private set; }
    public Guid? StorageId { get; private set; }

    public User User { get; private set; } = null!;
    public Storage? Storage { get; private set; }

    private readonly List<StorageWorkerUsage> _usages = [];
    public IReadOnlyCollection<StorageWorkerUsage> Usages => _usages.AsReadOnly();

    private StorageWorker() { } // EF Core

    public static StorageWorker Create(string name, string token, Guid userId, Guid? storageId)
    {
        return new StorageWorker
        {
            Name = name,
            Token = token,
            UserId = userId,
            StorageId = storageId
        };
    }

    public void RecordUsage()
    {
        _usages.Add(StorageWorkerUsage.Create(Id));
    }
}
