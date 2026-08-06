using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>Maps the skills a course grants.</summary>
public sealed class CourseSkillConfiguration : EntityConfiguration<CourseSkill>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "CourseSkills";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<CourseSkill> builder)
    {
        builder.Property(courseSkill => courseSkill.GrantedProficiency).IsRequired();

        builder.HasOne(courseSkill => courseSkill.Skill)
            .WithMany()
            .HasForeignKey(courseSkill => courseSkill.SkillId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(courseSkill => new { courseSkill.CourseId, courseSkill.SkillId }).IsUnique();
    }
}
