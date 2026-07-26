using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Persistence;

public sealed class DmsDbContext(
    DbContextOptions<DmsDbContext> options) : DbContext(options)
{
    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<DocumentType> DocumentTypes => Set<DocumentType>();

    public DbSet<DocumentKeyword> DocumentKeywords => Set<DocumentKeyword>();

    public DbSet<StoredDocument> Documents => Set<StoredDocument>();

    public DbSet<TenantStorageConfig> TenantStorageConfigs => Set<TenantStorageConfig>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(
            typeof(DmsDbContext).Assembly);
    }
}