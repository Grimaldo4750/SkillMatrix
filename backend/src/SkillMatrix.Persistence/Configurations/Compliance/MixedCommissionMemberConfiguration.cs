using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Persistence.Configurations.Compliance;

/// <summary>Maps a member of a mixed commission.</summary>
public sealed class MixedCommissionMemberConfiguration : EntityConfiguration<MixedCommissionMember>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.ComplianceSchema;

    /// <inheritdoc />
    protected override string TableName => "MixedCommissionMembers";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<MixedCommissionMember> builder)
    {
        builder.Property(member => member.RepresentedSide).IsRequired();
        builder.Property(member => member.Position).IsRequired();
        builder.Property(member => member.MemberFrom).IsRequired();

        builder.HasOne(member => member.Employee)
            .WithMany()
            .HasForeignKey(member => member.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(member => new { member.MixedCommissionId, member.EmployeeId, member.MemberFrom });
    }
}
