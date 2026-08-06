using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Domain.Repositories.Compliance;

/// <summary>
/// Data access for the official thematic-area catalog. The catalog is seeded rather than
/// created through the interface, which is why no insertion is exposed.
/// </summary>
public interface IThematicAreaRepository : IReadRepository<ThematicArea>
{
    /// <summary>Stages an existing record for modification of its English display label.</summary>
    /// <param name="entity">The record to modify.</param>
    void Update(ThematicArea entity);

    /// <summary>
    /// Declares the concurrency token value the caller last read, so a write that targets a
    /// record someone else has since changed resolves to a conflict instead of a silent
    /// overwrite. Called before <see cref="Update" />.
    /// </summary>
    /// <param name="entity">The record the caller intends to modify.</param>
    /// <param name="expectedRowVersion">The row version the caller read before this operation.</param>
    void SetExpectedVersion(ThematicArea entity, byte[] expectedRowVersion);
}
