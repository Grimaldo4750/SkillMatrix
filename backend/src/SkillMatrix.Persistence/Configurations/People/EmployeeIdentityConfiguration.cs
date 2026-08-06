using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.People;

namespace SkillMatrix.Persistence.Configurations.People;

/// <summary>
/// Maps the association between a worker and an account at the identity provider.
///
/// The key is the worker's own identifier rather than one of its own, so a second association
/// for the same worker cannot be inserted at all — the rule holds in the schema and cannot be
/// lost to a race between two concurrent requests. One account per worker within an organization
/// is enforced by the unique index below, for the same reason.
/// </summary>
public sealed class EmployeeIdentityConfiguration : EntityConfiguration<EmployeeIdentity>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.PeopleSchema;

    /// <inheritdoc />
    protected override string TableName => "EmployeeIdentities";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<EmployeeIdentity> builder)
    {
        builder.Property(identity => identity.Id).HasColumnName("EmployeeId");
        builder.Property(identity => identity.UserId).IsRequired();

        builder
            .HasOne(identity => identity.Employee)
            .WithOne()
            .HasForeignKey<EmployeeIdentity>(identity => identity.Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasIndex(nameof(ITenantScoped.TenantId), nameof(EmployeeIdentity.UserId))
            .HasDatabaseName("IX_EmployeeIdentities_TenantId_UserId")
            .IsUnique();
    }
}
