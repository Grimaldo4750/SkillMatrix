using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Risk;

namespace SkillMatrix.Persistence.Configurations.Risk;

/// <summary>
/// Maps a risk assessment of a job position level. The score and the resolved band are stored
/// rather than recomputed, so a later change to the scales cannot silently restate a past
/// assessment.
/// </summary>
public sealed class JobPositionRiskAssessmentConfiguration : EntityConfiguration<JobPositionRiskAssessment>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.RiskSchema;

    /// <inheritdoc />
    protected override string TableName => "JobPositionRiskAssessments";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<JobPositionRiskAssessment> builder)
    {
        builder.Property(assessment => assessment.Score).IsRequired();
        builder.Property(assessment => assessment.AssessedOn).IsRequired();
        builder.Property(assessment => assessment.Justification).IsRequired().HasMaxLength(ReasonLength);

        builder.HasOne(assessment => assessment.JobPositionLevel)
            .WithMany()
            .HasForeignKey(assessment => assessment.JobPositionLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(assessment => assessment.RiskProbabilityLevel)
            .WithMany()
            .HasForeignKey(assessment => assessment.RiskProbabilityLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(assessment => assessment.RiskImpactLevel)
            .WithMany()
            .HasForeignKey(assessment => assessment.RiskImpactLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(assessment => assessment.RiskThreshold)
            .WithMany()
            .HasForeignKey(assessment => assessment.RiskThresholdId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(assessment => assessment.AssessedByEmployee)
            .WithMany()
            .HasForeignKey(assessment => assessment.AssessedByEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(assessment => assessment.JobPositionLevelId);
    }
}
