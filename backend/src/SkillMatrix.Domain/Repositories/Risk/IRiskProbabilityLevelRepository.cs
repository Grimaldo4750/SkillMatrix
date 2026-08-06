using SkillMatrix.Domain.Entities.Risk;

namespace SkillMatrix.Domain.Repositories.Risk;

/// <summary>
/// Data access for the probability scale. The scale is seeded at exactly five levels and no
/// insertion or removal is exposed, so the matrix can never be left incomplete.
/// </summary>
public interface IRiskProbabilityLevelRepository : IReadRepository<RiskProbabilityLevel>
{
    /// <summary>Stages an existing level for modification of its wording and colour token.</summary>
    /// <param name="entity">The level to modify.</param>
    void Update(RiskProbabilityLevel entity);

    /// <summary>Retrieves all five levels in ascending order of value.</summary>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The levels of the scale.</returns>
    Task<IReadOnlyList<RiskProbabilityLevel>> GetScaleAsync(CancellationToken cancellationToken);

    /// <summary>Declares the concurrency token value the caller last read. Called before <see cref="Update" />.</summary>
    /// <param name="entity">The record the caller intends to modify.</param>
    /// <param name="expectedRowVersion">The row version the caller read before this operation.</param>
    void SetExpectedVersion(RiskProbabilityLevel entity, byte[] expectedRowVersion);

    /// <summary>
    /// Stages a new row. Exposed only so an organization's matrix can be brought into
    /// existence as a complete set; the scale has no create use case for a single row, which
    /// is what keeps it a fixed size.
    /// </summary>
    /// <param name="level">The row to insert.</param>
    void Add(RiskProbabilityLevel level);
}
