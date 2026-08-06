namespace SkillMatrix.Application.Features.RiskThresholds;

/// <summary>A contiguous band of scores mapped to a named risk level, as returned to a caller.</summary>
/// <param name="Id">Identifier of the band.</param>
/// <param name="MinimumScore">Lowest score the band covers.</param>
/// <param name="MaximumScore">Highest score the band covers.</param>
/// <param name="RiskLevelName">Name of the risk level the band resolves to.</param>
/// <param name="ColorToken">Design-system colour token used to render the band.</param>
/// <param name="IsActive">Whether the band is currently active.</param>
/// <param name="CreatedOn">Instant the band was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record RiskThresholdResult(
    Guid Id,
    int MinimumScore,
    int MaximumScore,
    string RiskLevelName,
    string ColorToken,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
