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
}
