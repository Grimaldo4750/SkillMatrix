using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>
/// Maps competencies held on the ILUO scale. The rule that a critical skill requires at least
/// one coverage requirement is enforced by the handler, because a table constraint cannot see
/// across the relationship at insert time.
/// </summary>
public sealed class SkillConfiguration : EntityConfiguration<Skill>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "Skills";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<Skill> builder)
    {
        builder.Property(skill => skill.Code).IsRequired().HasMaxLength(CodeLength);
        builder.Property(skill => skill.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(skill => skill.Description).HasMaxLength(DescriptionLength);
        builder.Property(skill => skill.IsCritical).IsRequired();
        builder.Property(skill => skill.Expires).IsRequired();
        builder.Property(skill => skill.RequiresCertification).IsRequired();

        builder.HasOne(skill => skill.SkillCategory)
            .WithMany(category => category.Skills)
            .HasForeignKey(skill => skill.SkillCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(skill => skill.CoverageRequirements)
            .WithOne(requirement => requirement.Skill)
            .HasForeignKey(requirement => requirement.SkillId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(skill => skill.Code).IsUnique();
        builder.HasIndex(skill => skill.SkillCategoryId);
    }
}
