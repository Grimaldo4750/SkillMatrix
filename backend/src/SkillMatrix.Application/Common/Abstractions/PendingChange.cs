using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>
/// One staged, not yet written change, described in terms the audit trail records. The state
/// snapshots are serialized documents so that one row accounts for a whole operation however
/// many fields it touched.
/// </summary>
/// <param name="EntityType">Name of the entity type the change affects.</param>
/// <param name="EntityId">Identifier of the record the change affects.</param>
/// <param name="Action">Which kind of mutating operation the change represents.</param>
/// <param name="BeforeState">State before the change, absent on creation.</param>
/// <param name="AfterState">State after the change, absent on hard deletion.</param>
public sealed record PendingChange(
    string EntityType,
    Guid EntityId,
    AuditAction Action,
    string? BeforeState,
    string? AfterState);
