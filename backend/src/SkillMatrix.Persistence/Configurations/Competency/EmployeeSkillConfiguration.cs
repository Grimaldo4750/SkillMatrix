using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>
/// Maps one cell of the skills matrix. The expiry date is a plain stored value, never
/// recomputed from the skill's current validity, so a later change to that validity cannot
/// rewrite an already achieved qualification.
/// </summary>
public sealed class EmployeeSkillConfiguration : EntityConfiguration<EmployeeSkill>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "EmployeeSkills";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<EmployeeSkill> builder)
    {
        builder.Property(employeeSkill => employeeSkill.CurrentProficiency).IsRequired();
        builder.Property(employeeSkill => employeeSkill.AchievedOn).IsRequired();
        builder.Property(employeeSkill => employeeSkill.Status).IsRequired();

        builder.HasOne(employeeSkill => employeeSkill.Employee)
            .WithMany()
            .HasForeignKey(employeeSkill => employeeSkill.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(employeeSkill => employeeSkill.Skill)
            .WithMany()
            .HasForeignKey(employeeSkill => employeeSkill.SkillId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(employeeSkill => employeeSkill.LastEvaluatedByEmployee)
            .WithMany()
            .HasForeignKey(employeeSkill => employeeSkill.LastEvaluatedByEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(employeeSkill => new { employeeSkill.EmployeeId, employeeSkill.SkillId }).IsUnique();
    }
}
