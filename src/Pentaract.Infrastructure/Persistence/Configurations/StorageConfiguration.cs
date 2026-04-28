using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pentaract.Domain.Entities;

namespace Pentaract.Infrastructure.Persistence.Configurations;

public class StorageConfiguration : IEntityTypeConfiguration<Storage>
{
    public void Configure(EntityTypeBuilder<Storage> builder)
    {
        builder.ToTable("storages");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.Name).HasColumnName("name").HasMaxLength(255).IsRequired();
        builder.Property(s => s.ChatId).HasColumnName("chat_id").IsRequired();
        builder.HasIndex(s => s.ChatId).IsUnique();

        builder.HasMany(s => s.AccessList).WithOne(a => a.Storage).HasForeignKey(a => a.StorageId);
        builder.HasMany(s => s.Workers).WithOne(w => w.Storage).HasForeignKey(w => w.StorageId);
    }
}
