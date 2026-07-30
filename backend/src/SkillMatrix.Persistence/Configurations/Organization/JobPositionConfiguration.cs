using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Organization;

namespace SkillMatrix.Persistence.Configurations.Organization;

/// <summary>Maps job positions of a department.</summary>
public sealed class JobPositionConfiguration : EntityConfiguration<JobPosition>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.OrganizationSchema;

    /// <inheritdoc />
    protected override string TableName => "JobPositions";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<JobPosition> builder)
    {
        builder.Property(position => position.Code).IsRequired().HasMaxLength(CodeLength);
        builder.Property(position => position.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(position => position.Description).HasMaxLength(DescriptionLength);

        builder.HasOne(position => position.Department)
            .WithMany(department => department.JobPositions)
            .HasForeignKey(position => position.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(position => new { position.DepartmentId, position.Code }).IsUnique();
    }
}
