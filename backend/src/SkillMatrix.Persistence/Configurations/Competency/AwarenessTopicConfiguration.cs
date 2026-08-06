using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>Maps topics workers must be made aware of.</summary>
public sealed class AwarenessTopicConfiguration : EntityConfiguration<AwarenessTopic>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "AwarenessTopics";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<AwarenessTopic> builder)
    {
        builder.Property(topic => topic.Code).IsRequired().HasMaxLength(CodeLength);
        builder.Property(topic => topic.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(topic => topic.Description).HasMaxLength(DescriptionLength);
        builder.Property(topic => topic.AppliesToAllEmployees).IsRequired();

        builder.HasMany(topic => topic.JobPositions)
            .WithMany()
            .UsingEntity(join => join.ToTable("AwarenessTopicJobPositions", Schema));

        builder.HasIndex(topic => topic.Code).IsUnique();
    }
}
