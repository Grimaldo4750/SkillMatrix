using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Risk;

namespace SkillMatrix.Persistence.Configurations.Risk;

/// <summary>
/// Maps the probability scale. The set holds exactly five rows, created when an organization is
/// provisioned; that fixed size is enforced by exposing no create or delete use case, not by a
/// table constraint.
///
/// The rows are not baked into a migration: the scale belongs to one organization, and a seeded
/// row's identifier must be fixed, so every organization after the first would have received an
/// empty scale it has no use case to populate.
/// </summary>
public sealed class RiskProbabilityLevelConfiguration : EntityConfiguration<RiskProbabilityLevel>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.RiskSchema;

    /// <inheritdoc />
    protected override string TableName => "RiskProbabilityLevels";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<RiskProbabilityLevel> builder)
    {
        builder.Property(level => level.Value).IsRequired();
        builder.Property(level => level.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(level => level.Description).HasMaxLength(DescriptionLength);
        builder.Property(level => level.ColorToken).IsRequired().HasMaxLength(CodeLength);

        builder.HasIndex("TenantId", "Value").IsUnique();

    }
}
