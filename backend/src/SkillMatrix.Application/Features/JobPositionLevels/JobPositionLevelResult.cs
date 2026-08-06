namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>An internal grade of a job position, as returned to a caller.</summary>
/// <param name="Id">Identifier of the level.</param>
/// <param name="JobPositionId">Identifier of the job position the level belongs to.</param>
/// <param name="Code">Short code, unique within the job position.</param>
/// <param name="Name">Common name of the level.</param>
/// <param name="Ordinal">Progression order within the job position. Unique within it.</param>
/// <param name="IsActive">Whether the level is currently active.</param>
/// <param name="CreatedOn">Instant the level was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record JobPositionLevelResult(
    Guid Id,
    Guid JobPositionId,
    string Code,
    string Name,
    int Ordinal,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
