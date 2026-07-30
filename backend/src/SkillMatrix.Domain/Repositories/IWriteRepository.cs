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
}
