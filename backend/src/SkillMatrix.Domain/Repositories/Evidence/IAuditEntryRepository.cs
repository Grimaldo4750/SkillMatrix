using SkillMatrix.Domain.Entities.Evidence;

namespace SkillMatrix.Domain.Repositories.Evidence;

/// <summary>
/// Append-only data access for the audit trail. No update and no removal is exposed, because
/// an audit trail that can be edited evidences nothing.
/// </summary>
public interface IAuditEntryRepository
{
    /// <summary>Stages one audit entry for insertion.</summary>
    /// <param name="entry">The entry to append.</param>
    void Append(AuditEntry entry);

    /// <summary>Retrieves the recorded history of one record, most recent first.</summary>
    /// <param name="entityType">Name of the entity type.</param>
    /// <param name="entityId">Identifier of the record.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The entries recorded against the record.</returns>
    Task<IReadOnlyList<AuditEntry>> GetHistoryAsync(
        string entityType,
        Guid entityId,
        CancellationToken cancellationToken);
}
