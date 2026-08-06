using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Evidence;

namespace SkillMatrix.Persistence.Configurations.Evidence;

/// <summary>Maps classifications of evidence documents.</summary>
public sealed class DocumentTypeConfiguration : EntityConfiguration<DocumentType>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.EvidenceSchema;

    /// <inheritdoc />
    protected override string TableName => "DocumentTypes";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<DocumentType> builder)
    {
        builder.Property(type => type.Code).IsRequired().HasMaxLength(CodeLength);
        builder.Property(type => type.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(type => type.IsLegallyRequired).IsRequired();

        builder.HasIndex("TenantId", "Code").IsUnique();
    }
}
