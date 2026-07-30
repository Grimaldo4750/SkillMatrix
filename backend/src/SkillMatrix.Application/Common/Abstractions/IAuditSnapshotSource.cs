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
    /// <summary>Describes every staged change in terms the audit trail records.</summary>
    /// <returns>The staged changes, empty when the operation changed nothing.</returns>
    IReadOnlyList<PendingChange> CapturePendingChanges();
}
