using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>Maps the requirement profile of a job position level.</summary>
public sealed class JobPositionRequirementConfiguration : EntityConfiguration<JobPositionRequirement>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "JobPositionRequirements";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<JobPositionRequirement> builder)
    {
        builder.Property(requirement => requirement.MinimumProficiency).IsRequired();
        builder.Property(requirement => requirement.IsMandatory).IsRequired();

        builder.HasOne(requirement => requirement.JobPositionLevel)
            .WithMany()
            .HasForeignKey(requirement => requirement.JobPositionLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(requirement => requirement.Skill)
            .WithMany()
            .HasForeignKey(requirement => requirement.SkillId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(requirement => new { requirement.JobPositionLevelId, requirement.SkillId })
            .IsUnique();
    }
}
