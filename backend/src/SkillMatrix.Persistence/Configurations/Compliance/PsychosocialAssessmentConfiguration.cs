using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>
/// Maps individual psychosocial results. Confidential: the repository that reads this table is
/// gated by the psychosocial scope, never exposed through the general employee read path.
/// </summary>
public sealed class PsychosocialAssessmentConfiguration : EntityConfiguration<PsychosocialAssessment>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "PsychosocialAssessments";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<PsychosocialAssessment> builder)
    {
        builder.Property(assessment => assessment.RiskLevel).IsRequired();
        builder.Property(assessment => assessment.RecordedOn).IsRequired();

        builder.HasOne(assessment => assessment.Employee)
            .WithMany()
            .HasForeignKey(assessment => assessment.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(assessment => new { assessment.PsychosocialCampaignId, assessment.EmployeeId })
            .IsUnique();
    }
}
