using SkillMatrix.Domain.Entities.Risk;

namespace SkillMatrix.Domain.Repositories.Risk;

/// <summary>
/// Data access for the score bands of the risk matrix. The set is only ever valid as a whole,
/// so it is replaced atomically rather than edited row by row.
/// </summary>
public interface IRiskThresholdRepository : IReadRepository<RiskThreshold>
{
    /// <summary>Retrieves the whole set in ascending order of minimum score.</summary>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The bands of the matrix.</returns>
    Task<IReadOnlyList<RiskThreshold>> GetSetAsync(CancellationToken cancellationToken);

    /// <summary>Stages the whole set for replacement by the supplied bands.</summary>
    /// <param name="existing">The bands currently stored.</param>
    /// <param name="replacement">The bands that replace them.</param>
    void ReplaceSet(IReadOnlyList<RiskThreshold> existing, IReadOnlyList<RiskThreshold> replacement);

    /// <summary>
    /// Stages a new row. Exposed only so an organization's matrix can be brought into
    /// existence as a complete set; the scale has no create use case for a single row, which
    /// is what keeps it a fixed size.
    /// </summary>
    /// <param name="level">The row to insert.</param>
    void Add(RiskThreshold level);
}
