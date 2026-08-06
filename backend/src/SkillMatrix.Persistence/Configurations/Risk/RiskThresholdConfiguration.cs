using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Risk;
using SkillMatrix.Persistence.Seed;

namespace SkillMatrix.Persistence.Configurations.Risk;

/// <summary>
/// Maps the score bands of the risk matrix, seeded via <c>HasData</c>. Coverage of every score
/// from one to twenty-five with no gap and no overlap is validated by the handler across the
/// whole set on every subsequent write, because no single row's constraint can express a rule
/// about the set as a whole.
/// </summary>
public sealed class RiskThresholdConfiguration : EntityConfiguration<RiskThreshold>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.RiskSchema;

    /// <inheritdoc />
    protected override string TableName => "RiskThresholds";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<RiskThreshold> builder)
    {
        builder.Property(threshold => threshold.MinimumScore).IsRequired();
        builder.Property(threshold => threshold.MaximumScore).IsRequired();
        builder.Property(threshold => threshold.RiskLevelName).IsRequired().HasMaxLength(NameLength);
        builder.Property(threshold => threshold.ColorToken).IsRequired().HasMaxLength(CodeLength);

        builder.HasIndex(threshold => threshold.MinimumScore).IsUnique();

        builder.HasData(RiskScaleSeedData.Thresholds.Select(seed => new
        {
            seed.Id,
            seed.MinimumScore,
            seed.MaximumScore,
            seed.RiskLevelName,
            seed.ColorToken,
            IsActive = true,
            CreatedOn = RiskScaleSeedData.SeededOn,
        }));
    }
}
