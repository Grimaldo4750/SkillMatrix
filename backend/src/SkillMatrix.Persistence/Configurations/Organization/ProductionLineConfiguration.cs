using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Organization;

namespace SkillMatrix.Persistence.Configurations.Organization;

/// <summary>Maps production lines of a department.</summary>
public sealed class ProductionLineConfiguration : EntityConfiguration<ProductionLine>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.OrganizationSchema;

    /// <inheritdoc />
    protected override string TableName => "ProductionLines";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<ProductionLine> builder)
    {
        builder.Property(line => line.Code).IsRequired().HasMaxLength(CodeLength);
        builder.Property(line => line.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(line => line.Description).HasMaxLength(DescriptionLength);

        builder.HasOne(line => line.Department)
            .WithMany(department => department.ProductionLines)
            .HasForeignKey(line => line.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(line => new { line.DepartmentId, line.Code }).IsUnique();
    }
}
