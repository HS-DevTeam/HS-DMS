using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DMS.Infrastructure.Persistence.Configurations;

public sealed class DocumentKeywordConfig
    : IEntityTypeConfiguration<DocumentKeyword>
{
    public void Configure(
        EntityTypeBuilder<DocumentKeyword> builder)
    {
        builder.ToTable("DocumentKeywords");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Value)
            .HasMaxLength(250)
            .IsRequired();
    }
}