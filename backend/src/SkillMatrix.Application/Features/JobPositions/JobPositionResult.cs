namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>A job position of a department, as returned to a caller.</summary>
/// <param name="Id">Identifier of the job position.</param>
/// <param name="DepartmentId">Identifier of the department the job position belongs to.</param>
/// <param name="Code">Short code, unique within the department.</param>
/// <param name="Name">Common name of the job position.</param>
/// <param name="Description">Optional explanation of the responsibilities it carries.</param>
/// <param name="IsActive">Whether the job position is currently active.</param>
/// <param name="CreatedOn">Instant the job position was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record JobPositionResult(
    Guid Id,
    Guid DepartmentId,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
