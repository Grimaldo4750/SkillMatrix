using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Risk;

namespace SkillMatrix.Persistence.Configurations.Risk;

/// <summary>
/// Maps the impact scale, following the same fixed-size rule as probability.
///
/// The scale belongs to one organization, so its five rows are created when an organization is
/// provisioned rather than baked into a migration. Seeded rows carry fixed identifiers by
/// necessity, and a fixed identifier can belong to only one organization — every organization
/// after the first would have received an empty scale it has no use case to populate.
/// </summary>
public sealed class RiskImpactLevelConfiguration : EntityConfiguration<RiskImpactLevel>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.RiskSchema;

    /// <inheritdoc />
    protected override string TableName => "RiskImpactLevels";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<RiskImpactLevel> builder)
    {
        builder.Property(level => level.Value).IsRequired();
        builder.Property(level => level.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(level => level.Description).HasMaxLength(DescriptionLength);
        builder.Property(level => level.ColorToken).IsRequired().HasMaxLength(CodeLength);

        builder.HasIndex("TenantId", "Value").IsUnique();

    }
}
