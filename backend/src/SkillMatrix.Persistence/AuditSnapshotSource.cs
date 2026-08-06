using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Persistence;

/// <summary>
/// Reads the changes a handler has staged but not yet written, from the session's change
/// tracker, and reports them in the shape the audit trail records. This is the implementation
/// side of the abstraction Application declares: the before-change state is only knowable here,
/// where the tracker lives, while the decision to audit stays in the application pipeline.
///
/// <see cref="Domain.Entities.Evidence.AuditEntry" /> deliberately does not derive from
/// <see cref="Entity" />, so it is never itself picked up here — auditing the audit trail would
/// be a contradiction in terms.
/// </summary>
public sealed class AuditSnapshotSource : IAuditSnapshotSource
{
    private readonly SkillMatrixDbContext context;

    /// <summary>Creates the source over the given session.</summary>
    /// <param name="context">The session whose tracked changes are reported.</param>
    public AuditSnapshotSource(SkillMatrixDbContext context) => this.context = context;

    /// <inheritdoc />
    public IReadOnlyList<PendingChange> CapturePendingChanges(DateTimeOffset occurredOn)
    {
        var changes = new List<PendingChange>();

        foreach (var entry in context.ChangeTracker.Entries<Entity>())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified or EntityState.Deleted))
            {
                continue;
            }

            if (entry.State == EntityState.Added)
            {
                entry.Entity.StampCreation(occurredOn);
            }

            var action = ResolveAction(entry);
            var beforeState = entry.State == EntityState.Added ? null : Serialize(entry.OriginalValues);
            var afterState = entry.State == EntityState.Deleted ? null : Serialize(entry.CurrentValues);

            changes.Add(new PendingChange(entry.Entity.GetType().Name, entry.Entity.Id, action, beforeState, afterState));
        }

        return changes;
    }

    private static AuditAction ResolveAction(EntityEntry<Entity> entry)
    {
        if (entry.State == EntityState.Added)
        {
            return AuditAction.Created;
        }

        if (entry.State == EntityState.Deleted)
        {
            return AuditAction.HardDeleted;
        }

        var wasActive = entry.OriginalValues.GetValue<bool>(nameof(Entity.IsActive));
        var isActive = entry.CurrentValues.GetValue<bool>(nameof(Entity.IsActive));

        return (wasActive, isActive) switch
        {
            (true, false) => AuditAction.Deactivated,
            (false, true) => AuditAction.Activated,
            _ => AuditAction.Updated,
        };
    }

    private static string Serialize(PropertyValues values)
    {
        var snapshot = new Dictionary<string, object?>();

        foreach (var property in values.Properties)
        {
            snapshot[property.Name] = values[property.Name];
        }

        return JsonSerializer.Serialize(snapshot);
    }
}
