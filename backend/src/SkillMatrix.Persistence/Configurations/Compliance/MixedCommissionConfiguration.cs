using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>
/// Maps the mixed training, instruction and productivity commission of a work centre. The
/// representation-parity and officer rules checked on activation are handler-level rules.
/// </summary>
public sealed class MixedCommissionConfiguration : EntityConfiguration<MixedCommission>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "MixedCommissions";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<MixedCommission> builder)
    {
        builder.Property(commission => commission.EstablishedOn).IsRequired();
        builder.Property(commission => commission.RegistrationIdentifier).HasMaxLength(CodeLength);
        builder.Property(commission => commission.ValidFrom).IsRequired();
        builder.Property(commission => commission.ValidTo).IsRequired();
        builder.Property(commission => commission.Status).IsRequired();
        builder.Property(commission => commission.IsLegallyRequired).IsRequired();

        builder.HasMany(commission => commission.Members)
            .WithOne(member => member.MixedCommission)
            .HasForeignKey(member => member.MixedCommissionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(commission => commission.PlantId);
    }
}
