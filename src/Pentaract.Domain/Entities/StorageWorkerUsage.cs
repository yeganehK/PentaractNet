namespace Pentaract.Domain.Entities;

public class StorageWorkerUsage : BaseEntity
{
    public Guid StorageWorkerId { get; private set; }
    public DateTime Dt { get; private set; }

    public StorageWorker StorageWorker { get; private set; } = null!;

    private StorageWorkerUsage() { } // EF Core

    public static StorageWorkerUsage Create(Guid storageWorkerId)
    {
        return new StorageWorkerUsage
        {
            StorageWorkerId = storageWorkerId,
            Dt = DateTime.UtcNow
        };
    }
}
