using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Evidence;

/// <summary>
/// The single system-wide audit trail. One row is written for every mutating operation, by a
/// cross-cutting mechanism rather than by any handler, inside the same transaction as the
/// change it records.
///
/// This type deliberately does not derive from the entity base contract. Being append-only it
/// is never deactivated and never updated, so an active state and a concurrency token would be
/// meaningless on it. It is the only exemption, and the exemption is not extended to any other
/// type.
/// </summary>
public sealed class AuditEntry : ITenantScoped
{
    /// <summary>Identifier of the entry, generated as a time-ordered value.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Name of the entity type the operation affected.</summary>
    public required string EntityType { get; set; }

    /// <summary>Identifier of the record the operation affected.</summary>
    public required Guid EntityId { get; set; }

    /// <summary>Which kind of mutating operation took place.</summary>
    public required AuditAction Action { get; set; }

    /// <summary>Identifier of the acting user, taken from the calling identity.</summary>
    public required string ActingUserId { get; set; }

    /// <summary>Display name of the acting user, as observed at the moment of the operation.</summary>
    public required string ActingUserDisplayName { get; set; }

    /// <summary>Instant, in coordinated universal time, at which the operation took place.</summary>
    public required DateTimeOffset OccurredOn { get; set; }

    /// <summary>Reason supplied by the caller, required for deactivation and activation.</summary>
    public string? Reason { get; set; }

    /// <summary>State of the record before the operation, absent on creation.</summary>
    public string? BeforeState { get; set; }

    /// <summary>State of the record after the operation, absent on hard deletion.</summary>
    public string? AfterState { get; set; }

    /// <inheritdoc />
    public Guid TenantId { get; private set; }

    /// <inheritdoc />
    public void StampTenant(Guid tenantId) => TenantId = tenantId;
}
