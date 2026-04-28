using Pentaract.Domain.Enums;

namespace Pentaract.Domain.Entities;

public class StorageAccess : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid StorageId { get; private set; }
    public AccessType AccessType { get; private set; }

    public User User { get; private set; } = null!;
    public Storage Storage { get; private set; } = null!;

    private StorageAccess() { } // EF Core

    public static StorageAccess Create(Guid userId, Guid storageId, AccessType accessType)
    {
        return new StorageAccess
        {
            UserId = userId,
            StorageId = storageId,
            AccessType = accessType
        };
    }

    public void UpdateAccessType(AccessType newAccessType)
    {
        AccessType = newAccessType;
    }
}
