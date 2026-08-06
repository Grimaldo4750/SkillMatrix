using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Repositories;

/// <summary>
/// Write operations shared by every entity. Removal is exposed for every entity because the
/// decision of whether removal is permitted belongs to the handler, not to the repository.
/// </summary>
/// <typeparam name="TEntity">The entity the repository serves.</typeparam>
public interface IWriteRepository<TEntity>
    where TEntity : Entity
{
    /// <summary>Stages a new record for insertion.</summary>
    /// <param name="entity">The record to insert.</param>
    void Add(TEntity entity);

    /// <summary>Stages an existing record for modification.</summary>
    /// <param name="entity">The record to modify.</param>
    void Update(TEntity entity);

    /// <summary>Stages an existing record for removal from the table.</summary>
    /// <param name="entity">The record to remove.</param>
    void Remove(TEntity entity);

    /// <summary>
    /// Declares the concurrency token value the caller last read, so a write that targets a
    /// record someone else has since changed resolves to a conflict instead of a silent
    /// overwrite. Called before <see cref="Update" /> or <see cref="Remove" /> on any record a
    /// caller supplied a row version for.
    /// </summary>
    /// <param name="entity">The record the caller intends to modify or remove.</param>
    /// <param name="expectedRowVersion">The row version the caller read before this operation.</param>
    void SetExpectedVersion(TEntity entity, byte[] expectedRowVersion);
}
