using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Evidence;

namespace SkillMatrix.Persistence.Configurations.Evidence;

/// <summary>
/// Maps the single system-wide audit trail. This type does not extend
/// <see cref="Configurations.EntityConfiguration{TEntity}" />: the trail is append-only and
/// therefore carries neither an active state nor a concurrency token, so the shared base has
/// nothing to apply to it.
///
/// <see cref="AuditEntry.BeforeState" /> and <see cref="AuditEntry.AfterState" /> are left
/// without an explicit column type here on purpose: an explicit provider column type is a
/// provider-specific concern the constitution confines to
/// <c>Persistence/Providers/[Provider]/</c>. The SQL Server provider registration applies it
/// through <see cref="Providers.SqlServer.SqlServerAuditModelCustomizer" />.
/// </summary>
public sealed class AuditEntryConfiguration : IEntityTypeConfiguration<AuditEntry>
{
    /// <summary>Maps the audit trail table.</summary>
    /// <param name="builder">The builder describing the entity.</param>
    public void Configure(EntityTypeBuilder<AuditEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("AuditEntries", SkillMatrixDbContext.EvidenceSchema);
        builder.HasKey(entry => entry.Id);
        builder.Property(entry => entry.Id).ValueGeneratedNever();

        builder.Property(entry => entry.EntityType).IsRequired().HasMaxLength(200);
        builder.Property(entry => entry.EntityId).IsRequired();
        builder.Property(entry => entry.Action).IsRequired();
        builder.Property(entry => entry.ActingUserId).IsRequired().HasMaxLength(200);
        builder.Property(entry => entry.ActingUserDisplayName).IsRequired().HasMaxLength(200);
        builder.Property(entry => entry.OccurredOn).IsRequired();
        builder.Property(entry => entry.Reason).HasMaxLength(500);
        builder.Property(entry => entry.TenantId).IsRequired();

        builder.HasIndex(entry => new { entry.TenantId, entry.EntityType, entry.EntityId, entry.OccurredOn });
        builder.HasIndex(entry => new { entry.TenantId, entry.OccurredOn });
    }
}
