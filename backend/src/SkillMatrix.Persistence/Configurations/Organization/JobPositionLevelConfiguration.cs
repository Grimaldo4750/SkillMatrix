using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Organization;

namespace SkillMatrix.Persistence.Configurations.Organization;

/// <summary>Maps internal levels of a job position.</summary>
public sealed class JobPositionLevelConfiguration : EntityConfiguration<JobPositionLevel>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.OrganizationSchema;

    /// <inheritdoc />
    protected override string TableName => "JobPositionLevels";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<JobPositionLevel> builder)
    {
        builder.Property(level => level.Code).IsRequired().HasMaxLength(CodeLength);
        builder.Property(level => level.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(level => level.Ordinal).IsRequired();

        builder.HasOne(level => level.JobPosition)
            .WithMany(position => position.Levels)
            .HasForeignKey(level => level.JobPositionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(level => new { level.JobPositionId, level.Code }).IsUnique();
        builder.HasIndex(level => new { level.JobPositionId, level.Ordinal }).IsUnique();
    }
}
