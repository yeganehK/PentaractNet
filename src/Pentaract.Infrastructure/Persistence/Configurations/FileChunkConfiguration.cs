using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pentaract.Domain.Entities;

namespace Pentaract.Infrastructure.Persistence.Configurations;

public class FileChunkConfiguration : IEntityTypeConfiguration<FileChunk>
{
    public void Configure(EntityTypeBuilder<FileChunk> builder)
    {
        builder.ToTable("file_chunks");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.FileId).HasColumnName("file_id").IsRequired();
        builder.Property(c => c.TelegramFileId).HasColumnName("telegram_file_id").HasMaxLength(255).IsRequired();
        builder.Property(c => c.Position).HasColumnName("position").IsRequired();
    }
}
