using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>Maps a course scheduled within a training plan.</summary>
public sealed class TrainingPlanItemConfiguration : EntityConfiguration<TrainingPlanItem>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "TrainingPlanItems";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<TrainingPlanItem> builder)
    {
        builder.Property(item => item.PlannedHeadcount).IsRequired();
        builder.Property(item => item.ScheduledFrom).IsRequired();
        builder.Property(item => item.ScheduledTo).IsRequired();

        builder.HasOne(item => item.Course)
            .WithMany()
            .HasForeignKey(item => item.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(item => item.TargetJobPositionLevel)
            .WithMany()
            .HasForeignKey(item => item.TargetJobPositionLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(item => item.TargetDepartment)
            .WithMany()
            .HasForeignKey(item => item.TargetDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
