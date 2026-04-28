using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pentaract.Domain.Entities;

namespace Pentaract.Infrastructure.Persistence.Configurations;

public class StorageWorkerUsageConfiguration : IEntityTypeConfiguration<StorageWorkerUsage>
{
    public void Configure(EntityTypeBuilder<StorageWorkerUsage> builder)
    {
        builder.ToTable("storage_workers_usages");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");
        builder.Property(u => u.StorageWorkerId).HasColumnName("storage_worker_id").IsRequired();
        builder.Property(u => u.Dt).HasColumnName("dt").HasDefaultValueSql("NOW()");
    }
}
