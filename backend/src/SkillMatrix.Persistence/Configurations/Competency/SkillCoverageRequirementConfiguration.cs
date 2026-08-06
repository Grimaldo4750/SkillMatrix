using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>Maps minimum staffing requirements of a skill on a production line and shift.</summary>
public sealed class SkillCoverageRequirementConfiguration : EntityConfiguration<SkillCoverageRequirement>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "SkillCoverageRequirements";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<SkillCoverageRequirement> builder)
    {
        builder.Property(requirement => requirement.MinimumProficiency).IsRequired();
        builder.Property(requirement => requirement.MinimumQualifiedHeadcount).IsRequired();

        builder.HasOne(requirement => requirement.ProductionLine)
            .WithMany()
            .HasForeignKey(requirement => requirement.ProductionLineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(requirement => requirement.Shift)
            .WithMany()
            .HasForeignKey(requirement => requirement.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(requirement => new
            {
                requirement.SkillId,
                requirement.ProductionLineId,
                requirement.ShiftId,
            })
            .IsUnique();
    }
}
