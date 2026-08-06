using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>Maps kinds of certification.</summary>
public sealed class CertificationTypeConfiguration : EntityConfiguration<CertificationType>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "CertificationTypes";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<CertificationType> builder)
    {
        builder.Property(type => type.Code).IsRequired().HasMaxLength(CodeLength);
        builder.Property(type => type.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(type => type.IssuerCategory).IsRequired();
        builder.Property(type => type.RequiresDocument).IsRequired();

        builder.HasIndex("TenantId", "Code").IsUnique();
    }
}
