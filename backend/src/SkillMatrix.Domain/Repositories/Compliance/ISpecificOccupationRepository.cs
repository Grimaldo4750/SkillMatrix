using SkillMatrix.Domain.Entities.Compliance;

namespace SkillMatrix.Domain.Repositories.Compliance;

/// <summary>
/// Data access for the official specific-occupation catalog, following the same seeded and
/// non-insertable rule as the thematic-area catalog.
/// </summary>
public interface ISpecificOccupationRepository : IReadRepository<SpecificOccupation>
{
    /// <summary>Stages an existing record for modification of its English display label.</summary>
    /// <param name="entity">The record to modify.</param>
    void Update(SpecificOccupation entity);

    /// <summary>
    /// Declares the concurrency token value the caller last read, so a write that targets a
    /// record someone else has since changed resolves to a conflict instead of a silent
    /// overwrite. Called before <see cref="Update" />.
    /// </summary>
    /// <param name="entity">The record the caller intends to modify.</param>
    /// <param name="expectedRowVersion">The row version the caller read before this operation.</param>
    void SetExpectedVersion(SpecificOccupation entity, byte[] expectedRowVersion);
}
