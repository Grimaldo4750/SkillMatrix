namespace SkillMatrix.Application.Features.RiskProbabilityLevels;

/// <summary>One of the five probability levels of the risk matrix, as returned to a caller.</summary>
/// <param name="Id">Identifier of the level.</param>
/// <param name="Value">Position on the scale, from one to five. Immutable.</param>
/// <param name="Name">Name shown for the level.</param>
/// <param name="Description">Explanation of when the level applies.</param>
/// <param name="ColorToken">Design-system colour token used to render the level.</param>
/// <param name="IsActive">Whether the level is currently active.</param>
/// <param name="CreatedOn">Instant the level was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record RiskProbabilityLevelResult(
    Guid Id,
    int Value,
    string Name,
    string? Description,
    string ColorToken,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
