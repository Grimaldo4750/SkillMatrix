using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Organization;

namespace SkillMatrix.Persistence.Configurations.Organization;

/// <summary>Maps areas of a work centre.</summary>
public sealed class AreaConfiguration : EntityConfiguration<Area>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.OrganizationSchema;

    /// <inheritdoc />
    protected override string TableName => "Areas";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<Area> builder)
    {
        builder.Property(area => area.Code).IsRequired().HasMaxLength(CodeLength);
        builder.Property(area => area.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(area => area.Description).HasMaxLength(DescriptionLength);

        builder.HasOne(area => area.Plant)
            .WithMany(plant => plant.Areas)
            .HasForeignKey(area => area.PlantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(area => new { area.PlantId, area.Code }).IsUnique();
    }
}
