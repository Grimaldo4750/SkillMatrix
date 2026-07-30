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
}
