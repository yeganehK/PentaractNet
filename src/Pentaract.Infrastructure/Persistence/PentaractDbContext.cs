using Microsoft.EntityFrameworkCore;
using Pentaract.Domain.Entities;
using Pentaract.Domain.Interfaces;

namespace Pentaract.Infrastructure.Persistence;

public class PentaractDbContext : DbContext, IUnitOfWork
{
    public DbSet<User> Users => Set<User>();
    public DbSet<ApiToken> ApiTokens => Set<ApiToken>();
    public DbSet<Storage> Storages => Set<Storage>();
    public DbSet<StorageAccess> Access => Set<StorageAccess>();
    public DbSet<StorageWorker> StorageWorkers => Set<StorageWorker>();
    public DbSet<StorageWorkerUsage> StorageWorkerUsages => Set<StorageWorkerUsage>();
    public DbSet<StorageFile> Files => Set<StorageFile>();
    public DbSet<FileChunk> FileChunks => Set<FileChunk>();

    public PentaractDbContext(DbContextOptions<PentaractDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PentaractDbContext).Assembly);

        // Register the access_type enum for PostgreSQL
        modelBuilder.HasPostgresEnum<Domain.Enums.AccessType>("access_type");
    }
}
