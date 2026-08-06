using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Risk;
using SkillMatrix.Persistence.Seed;

namespace SkillMatrix.Persistence.Configurations.Risk;

/// <summary>
/// Maps the probability scale. The set is seeded at exactly five rows via <c>HasData</c>, baked
/// into the initial migration; that fixed size is then enforced by exposing no create or delete
/// use case, not by a table constraint.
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

        builder.HasIndex(level => level.Value).IsUnique();

        builder.HasData(RiskScaleSeedData.ProbabilityLevels.Select(seed => new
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
