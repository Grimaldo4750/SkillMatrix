using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Persistence.Configurations.Organization;

/// <summary>Maps work centres.</summary>
public sealed class PlantConfiguration : EntityConfiguration<Plant>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.OrganizationSchema;

    /// <inheritdoc />
    protected override string TableName => "Plants";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<Plant> builder)
    {
        builder.Property(plant => plant.Code).IsRequired().HasMaxLength(CodeLength);
        builder.Property(plant => plant.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(plant => plant.LegalName).IsRequired().HasMaxLength(NameLength);
        builder.Property(plant => plant.Address).IsRequired().HasMaxLength(500);
        builder.Property(plant => plant.TimeZoneId).IsRequired().HasMaxLength(64);

        builder.Property(plant => plant.Rfc)
            .IsRequired()
            .HasMaxLength(13)
            .HasConversion(rfc => rfc.Value, value => Rfc.CreateForLegalEntity(value));

        builder.HasIndex(plant => plant.Code).IsUnique();
    }
}
