namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>A production line of a department, as returned to a caller.</summary>
/// <param name="Id">Identifier of the production line.</param>
/// <param name="DepartmentId">Identifier of the department the line belongs to.</param>
/// <param name="Code">Short code, unique within the department.</param>
/// <param name="Name">Common name of the line.</param>
/// <param name="Description">Optional explanation of what the line produces.</param>
/// <param name="IsActive">Whether the line is currently active.</param>
/// <param name="CreatedOn">Instant the line was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record ProductionLineResult(
    Guid Id,
    Guid DepartmentId,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
