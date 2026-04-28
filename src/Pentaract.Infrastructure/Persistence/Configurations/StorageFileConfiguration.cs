using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pentaract.Domain.Entities;

namespace Pentaract.Infrastructure.Persistence.Configurations;

public class StorageFileConfiguration : IEntityTypeConfiguration<StorageFile>
{
    public void Configure(EntityTypeBuilder<StorageFile> builder)
    {
        builder.ToTable("files");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).HasColumnName("id");
        builder.Property(f => f.Path).HasColumnName("path").IsRequired();
        builder.Property(f => f.Size).HasColumnName("size").IsRequired();
        builder.Property(f => f.StorageId).HasColumnName("storage_id").IsRequired();
        builder.Property(f => f.IsUploaded).HasColumnName("is_uploaded").IsRequired();

        builder.HasIndex(f => new { f.Path, f.StorageId }).IsUnique();

        builder.HasMany(f => f.Chunks).WithOne(c => c.File).HasForeignKey(c => c.FileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
