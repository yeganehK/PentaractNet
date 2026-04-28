using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pentaract.Domain.Entities;

namespace Pentaract.Infrastructure.Persistence.Configurations;

public class StorageAccessConfiguration : IEntityTypeConfiguration<StorageAccess>
{
    public void Configure(EntityTypeBuilder<StorageAccess> builder)
    {
        builder.ToTable("access");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(a => a.StorageId).HasColumnName("storage_id").IsRequired();
        builder.Property(a => a.AccessType).HasColumnName("access_type").IsRequired();

        builder.HasIndex(a => new { a.UserId, a.StorageId }).IsUnique();
    }
}
