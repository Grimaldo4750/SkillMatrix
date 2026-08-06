using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>
/// Maps the official thematic-area catalog. The official code and Spanish wording are mapped as
/// ordinary columns; their immutability is a handler-level rule, because the database has no way
/// to distinguish a legitimate seed load from an API write.
/// </summary>
public sealed class ThematicAreaConfiguration : EntityConfiguration<ThematicArea>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "ThematicAreas";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<ThematicArea> builder)
    {
        builder.Property(area => area.OfficialCode).IsRequired().HasMaxLength(CodeLength);
        builder.Property(area => area.OfficialName).IsRequired().HasMaxLength(NameLength);
        builder.Property(area => area.EnglishLabel).HasMaxLength(NameLength);

        builder.HasIndex(area => area.OfficialCode).IsUnique();
    }
}
