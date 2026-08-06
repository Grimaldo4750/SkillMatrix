using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>
/// Maps the plan and programs of training filed with the labour authority. The two-year period
/// limit is a handler-level rule, because it compares two columns rather than constraining one.
/// </summary>
public sealed class TrainingPlanConfiguration : EntityConfiguration<TrainingPlan>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "TrainingPlans";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<TrainingPlan> builder)
    {
        builder.Property(plan => plan.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(plan => plan.PeriodStart).IsRequired();
        builder.Property(plan => plan.PeriodEnd).IsRequired();
        builder.Property(plan => plan.Status).IsRequired();

        builder.HasOne(plan => plan.MixedCommission)
            .WithMany()
            .HasForeignKey(plan => plan.MixedCommissionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(plan => plan.Items)
            .WithOne(item => item.TrainingPlan)
            .HasForeignKey(item => item.TrainingPlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(plan => plan.PlantId);
    }
}
