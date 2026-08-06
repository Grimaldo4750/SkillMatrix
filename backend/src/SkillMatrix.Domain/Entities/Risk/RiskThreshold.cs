using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Risk;

/// <summary>
/// A contiguous band of scores mapped to a named risk level. The set is only ever valid as a
/// whole: it must cover every score from one to twenty-five exactly once, which is why it is
/// replaced atomically rather than edited row by row.
/// </summary>
public sealed class RiskThreshold : TenantEntity
{
    /// <summary>Lowest score the band covers.</summary>
    public required int MinimumScore { get; set; }

    /// <summary>Highest score the band covers.</summary>
    public required int MaximumScore { get; set; }

    /// <summary>Name of the risk level the band resolves to.</summary>
    public required string RiskLevelName { get; set; }

    /// <summary>Design-system colour token used to render the band.</summary>
    public required string ColorToken { get; set; }

    /// <summary>Indicates whether a score falls inside the band.</summary>
    /// <param name="score">The product of a probability value and an impact value.</param>
    /// <returns><see langword="true"/> when the score lies within the band.</returns>
    public bool Covers(int score) => score >= MinimumScore && score <= MaximumScore;
}
