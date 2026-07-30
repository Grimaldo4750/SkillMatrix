namespace SkillMatrix.Domain.Common;

/// <summary>
/// Base contract carried by every persisted entity. It holds exactly three infrastructural
/// members beyond the identifier — an active state, a concurrency token, and a creation
/// instant. Actor attribution, modification instants, and deactivation reasons deliberately
/// live in the audit trail instead of on the entity.
/// </summary>
public abstract class Entity
{
    /// <summary>Identifier of the record, generated as a time-ordered value before persistence.</summary>
    public Guid Id { get; protected set; } = Guid.CreateVersion7();

    /// <summary>Indicates whether the record is currently in use. Deactivation never removes the row.</summary>
    public bool IsActive { get; protected set; } = true;

    /// <summary>Optimistic concurrency token maintained by the database engine.</summary>
    public byte[] RowVersion { get; protected set; } = [];

    /// <summary>Instant, in coordinated universal time, at which the record was created.</summary>
    public DateTimeOffset CreatedOn { get; protected set; }

    /// <summary>Records the creation instant. Applied once, by the persistence layer, on insert.</summary>
    /// <param name="occurredOn">The instant the record was created.</param>
    public void StampCreation(DateTimeOffset occurredOn) => CreatedOn = occurredOn;

    /// <summary>Places the record in the inactive state. The reason is written to the audit trail.</summary>
    public void Deactivate() => IsActive = false;

    /// <summary>Returns the record to the active state. The reason is written to the audit trail.</summary>
    public void Activate() => IsActive = true;

    /// <summary>
    /// Applies the concurrency token the caller last read, so the persistence layer can detect a
    /// competing write and resolve it as a conflict rather than a silent overwrite.
    /// </summary>
    /// <param name="rowVersion">The token value the caller received when it read the record.</param>
    public void ApplyRowVersion(byte[] rowVersion) => RowVersion = rowVersion;
}
