using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>
/// Maps append-only competency assessments. A correction is a new row that references the row
/// it supersedes; no update path is mapped for the outcome fields.
/// </summary>
public sealed class SkillEvaluationConfiguration : EntityConfiguration<SkillEvaluation>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "SkillEvaluations";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<SkillEvaluation> builder)
    {
        builder.Property(evaluation => evaluation.ProficiencyAfter).IsRequired();
        builder.Property(evaluation => evaluation.EvaluationDate).IsRequired();
        builder.Property(evaluation => evaluation.Method).IsRequired();
        builder.Property(evaluation => evaluation.Outcome).IsRequired();
        builder.Property(evaluation => evaluation.Comments).HasMaxLength(DescriptionLength);
        builder.Property(evaluation => evaluation.CorrectionReason).HasMaxLength(ReasonLength);

        builder.HasOne(evaluation => evaluation.Employee)
            .WithMany()
            .HasForeignKey(evaluation => evaluation.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(evaluation => evaluation.Skill)
            .WithMany()
            .HasForeignKey(evaluation => evaluation.SkillId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(evaluation => evaluation.EvaluatorEmployee)
            .WithMany()
            .HasForeignKey(evaluation => evaluation.EvaluatorEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(evaluation => evaluation.Document)
            .WithMany()
            .HasForeignKey(evaluation => evaluation.DocumentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(evaluation => new { evaluation.EmployeeId, evaluation.SkillId });
    }
}
