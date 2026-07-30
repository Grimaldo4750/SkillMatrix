using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Organization;

namespace SkillMatrix.Persistence.Configurations.Organization;

/// <summary>Maps departments of an area.</summary>
public sealed class DepartmentConfiguration : EntityConfiguration<Department>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.OrganizationSchema;

    /// <inheritdoc />
    protected override string TableName => "Departments";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<Department> builder)
    {
        builder.Property(department => department.Code).IsRequired().HasMaxLength(CodeLength);
        builder.Property(department => department.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(department => department.Description).HasMaxLength(DescriptionLength);

        builder.HasOne(department => department.Area)
            .WithMany(area => area.Departments)
            .HasForeignKey(department => department.AreaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(department => new { department.AreaId, department.Code }).IsUnique();
    }
}
