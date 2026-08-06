namespace SkillMatrix.Application.Features.Departments;

/// <summary>A department of an area, as returned to a caller.</summary>
/// <param name="Id">Identifier of the department.</param>
/// <param name="AreaId">Identifier of the area the department belongs to.</param>
/// <param name="Code">Short code, unique within the area.</param>
/// <param name="Name">Common name of the department.</param>
/// <param name="Description">Optional explanation of what the department covers.</param>
/// <param name="IsActive">Whether the department is currently active.</param>
/// <param name="CreatedOn">Instant the department was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record DepartmentResult(
    Guid Id,
    Guid AreaId,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
