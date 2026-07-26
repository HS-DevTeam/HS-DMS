using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DMS.Infrastructure.Persistence.Configurations;

public sealed class TenantStorageConfigConfig
    : IEntityTypeConfiguration<TenantStorageConfig>
{
    public void Configure(
        EntityTypeBuilder<TenantStorageConfig> builder)
    {
        builder.ToTable("TenantStorageConfigs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Provider)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.ConfigurationJson)
            .IsRequired();

        builder.HasIndex(x => x.TenantId)
            .IsUnique()
            .HasFilter("\"IsActive\" = 1");

        builder.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(x => x.TenantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
