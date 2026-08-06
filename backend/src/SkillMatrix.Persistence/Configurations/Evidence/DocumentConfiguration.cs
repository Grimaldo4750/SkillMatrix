using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Evidence;

namespace SkillMatrix.Persistence.Configurations.Evidence;

/// <summary>
/// Maps evidence document metadata. The unique index on owner and hash is what rejects a
/// duplicate capture of the same content against the same record.
/// </summary>
public sealed class DocumentConfiguration : EntityConfiguration<Document>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.EvidenceSchema;

    /// <inheritdoc />
    protected override string TableName => "Documents";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<Document> builder)
    {
        builder.Property(document => document.OriginalFileName).IsRequired().HasMaxLength(NameLength);
        builder.Property(document => document.ContentType).IsRequired().HasMaxLength(CodeLength);
        builder.Property(document => document.SizeBytes).IsRequired();
        builder.Property(document => document.Sha256Hash).IsRequired().HasMaxLength(64);
        builder.Property(document => document.StorageKey).IsRequired().HasMaxLength(500);
        builder.Property(document => document.OwnerEntityType).IsRequired().HasMaxLength(NameLength);

        builder.HasOne(document => document.DocumentType)
            .WithMany()
            .HasForeignKey(document => document.DocumentTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(document => new
            {
                document.OwnerEntityType,
                document.OwnerEntityId,
                document.Sha256Hash,
            })
            .IsUnique();
    }
}
