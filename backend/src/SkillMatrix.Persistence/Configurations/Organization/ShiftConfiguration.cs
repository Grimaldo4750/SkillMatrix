using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Organization;

namespace SkillMatrix.Persistence.Configurations.Organization;

/// <summary>Maps shifts operated at a work centre.</summary>
public sealed class ShiftConfiguration : EntityConfiguration<Shift>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.OrganizationSchema;

    /// <inheritdoc />
    protected override string TableName => "Shifts";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<Shift> builder)
    {
        builder.Property(shift => shift.Code).IsRequired().HasMaxLength(CodeLength);
        builder.Property(shift => shift.Name).IsRequired().HasMaxLength(NameLength);
        builder.Property(shift => shift.StartTime).IsRequired();
        builder.Property(shift => shift.EndTime).IsRequired();
        builder.Property(shift => shift.CrossesMidnight).IsRequired();

        builder.HasOne(shift => shift.Plant)
            .WithMany(plant => plant.Shifts)
            .HasForeignKey(shift => shift.PlantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(shift => new { shift.PlantId, shift.Code }).IsUnique();
    }
}
