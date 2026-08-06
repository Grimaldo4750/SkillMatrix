using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>Maps the official specific-occupation catalog, following the same immutability rule.</summary>
public sealed class SpecificOccupationConfiguration : EntityConfiguration<SpecificOccupation>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "SpecificOccupations";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<SpecificOccupation> builder)
    {
        builder.Property(occupation => occupation.OfficialCode).IsRequired().HasMaxLength(CodeLength);
        builder.Property(occupation => occupation.OfficialName).IsRequired().HasMaxLength(NameLength);
        builder.Property(occupation => occupation.EnglishLabel).HasMaxLength(NameLength);

        builder.HasIndex(occupation => occupation.OfficialCode).IsUnique();
    }
}
