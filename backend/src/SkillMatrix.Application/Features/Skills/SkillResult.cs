namespace SkillMatrix.Application.Features.Skills;

/// <summary>A competency a worker can hold, as returned to a caller.</summary>
/// <param name="Id">Identifier of the skill.</param>
/// <param name="SkillCategoryId">Identifier of the category the skill belongs to.</param>
/// <param name="Code">Short code, unique across all skills.</param>
/// <param name="Name">Common name of the skill.</param>
/// <param name="Description">Optional explanation of what the skill covers.</param>
/// <param name="IsCritical">Whether a shortage of qualified people on this skill stops the line.</param>
/// <param name="Expires">Whether the qualification lapses and has to be renewed.</param>
/// <param name="ValidityMonths">How long the qualification stays valid, in whole months, when it expires.</param>
/// <param name="RequiresCertification">Whether achieving the skill requires a certification document.</param>
/// <param name="IsActive">Whether the skill is currently active.</param>
/// <param name="CreatedOn">Instant the skill was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record SkillResult(
    Guid Id,
    Guid SkillCategoryId,
    string Code,
    string Name,
    string? Description,
    bool IsCritical,
    bool Expires,
    int? ValidityMonths,
    bool RequiresCertification,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
