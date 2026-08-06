using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>Maps training courses.</summary>
public sealed class CourseConfiguration : EntityConfiguration<Course>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "Courses";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<Course> builder)
    {
        builder.Property(course => course.Code).IsRequired().HasMaxLength(CodeLength);
        builder.Property(course => course.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(course => course.Description).HasMaxLength(DescriptionLength);
        builder.Property(course => course.DurationHours).IsRequired();
        builder.Property(course => course.Modality).IsRequired();
        builder.Property(course => course.IsLegallyMandatory).IsRequired();

        builder.HasOne(course => course.ThematicArea)
            .WithMany()
            .HasForeignKey(course => course.ThematicAreaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(course => course.SpecificOccupation)
            .WithMany()
            .HasForeignKey(course => course.SpecificOccupationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(course => course.GrantedSkills)
            .WithOne(courseSkill => courseSkill.Course)
            .HasForeignKey(courseSkill => courseSkill.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(course => course.Code).IsUnique();
    }
}
