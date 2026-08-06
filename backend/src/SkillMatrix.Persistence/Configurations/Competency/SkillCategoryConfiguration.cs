using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>Maps groupings of skills.</summary>
public sealed class SkillCategoryConfiguration : EntityConfiguration<SkillCategory>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "SkillCategories";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<SkillCategory> builder)
    {
        builder.Property(category => category.Code).IsRequired().HasMaxLength(CodeLength);
        builder.Property(category => category.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(category => category.Description).HasMaxLength(DescriptionLength);

        builder.HasIndex(category => category.Code).IsUnique();
    }
}
