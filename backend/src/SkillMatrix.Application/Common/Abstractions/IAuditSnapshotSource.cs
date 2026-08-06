namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>
/// Reports the changes a handler has staged but not yet written, so the audit trail can record
/// what is about to happen.
///
/// This abstraction exists because the pre-change state is only knowable to the persistence
/// layer, while the auditing decision belongs to the application pipeline. Declaring the
/// contract here and implementing it there keeps dependencies pointing inward while leaving
/// auditing where the constitution puts cross-cutting behaviour.
/// </summary>
public interface IAuditSnapshotSource
{
    /// <summary>
    /// Stamps <c>CreatedOn</c> on every newly staged entity with the given instant, then
    /// describes every staged change in terms the audit trail records. Stamping happens here,
    /// against the same instant the audit trail uses, because it is the only point every create
    /// path passes through — a handler never sets <c>CreatedOn</c> itself.
    /// </summary>
    /// <param name="occurredOn">The instant to stamp on newly created entities.</param>
    /// <returns>The staged changes, empty when the operation changed nothing.</returns>
    IReadOnlyList<PendingChange> CapturePendingChanges(DateTimeOffset occurredOn);
}
