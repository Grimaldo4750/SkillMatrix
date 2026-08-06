using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Risk;
using SkillMatrix.Persistence.Seed;

namespace SkillMatrix.Persistence.Configurations.Risk;

/// <summary>
/// Maps the impact scale, seeded via <c>HasData</c> and following the same fixed-size rule as
/// probability.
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

        builder.HasIndex(level => level.Value).IsUnique();

        builder.HasData(RiskScaleSeedData.ImpactLevels.Select(seed => new
        {
            seed.Id,
            seed.Value,
            seed.Name,
            seed.ColorToken,
            IsActive = true,
            CreatedOn = RiskScaleSeedData.SeededOn,
        }));
    }
}
