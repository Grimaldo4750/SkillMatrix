using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.People;

namespace SkillMatrix.Persistence.Configurations.People;

/// <summary>
/// Maps placement history. The filtered unique index guarantees at the database level that a
/// worker never has more than one open assignment; overlap between closed periods is a
/// handler-level rule because a range comparison cannot be expressed as an index constraint.
/// </summary>
public sealed class EmployeeAssignmentConfiguration : EntityConfiguration<EmployeeAssignment>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.PeopleSchema;

    /// <inheritdoc />
    protected override string TableName => "EmployeeAssignments";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<EmployeeAssignment> builder)
    {
        builder.Property(assignment => assignment.EffectiveFrom).IsRequired();
        builder.Property(assignment => assignment.ChangeReason).HasMaxLength(ReasonLength);

        builder.HasOne(assignment => assignment.JobPositionLevel)
            .WithMany()
            .HasForeignKey(assignment => assignment.JobPositionLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(assignment => assignment.ProductionLine)
            .WithMany()
            .HasForeignKey(assignment => assignment.ProductionLineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(assignment => assignment.Shift)
            .WithMany()
            .HasForeignKey(assignment => assignment.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(assignment => new { assignment.EmployeeId, assignment.EffectiveFrom });

        builder
            .HasIndex("TenantId", "EmployeeId")
            .IsUnique()
            .HasFilter("[EffectiveTo] IS NULL")
            .HasDatabaseName("IX_EmployeeAssignments_OneOpenPerEmployee");
    }
}
