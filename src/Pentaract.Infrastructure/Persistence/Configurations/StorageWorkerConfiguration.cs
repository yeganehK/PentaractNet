using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pentaract.Domain.Entities;

namespace Pentaract.Infrastructure.Persistence.Configurations;

public class StorageWorkerConfiguration : IEntityTypeConfiguration<StorageWorker>
{
    public void Configure(EntityTypeBuilder<StorageWorker> builder)
    {
        builder.ToTable("storage_workers");
        builder.HasKey(w => w.Id);
        builder.Property(w => w.Id).HasColumnName("id");
        builder.Property(w => w.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
        builder.Property(w => w.Token).HasColumnName("token").HasMaxLength(255).IsRequired();
        builder.Property(w => w.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(w => w.StorageId).HasColumnName("storage_id");

        builder.HasIndex(w => w.Token).IsUnique();

        builder.HasMany(w => w.Usages).WithOne(u => u.StorageWorker).HasForeignKey(u => u.StorageWorkerId);
    }
}
