namespace SkillMatrix.Application.Features.Areas;

/// <summary>An area of a work centre, as returned to a caller.</summary>
/// <param name="Id">Identifier of the area.</param>
/// <param name="PlantId">Identifier of the plant the area belongs to.</param>
/// <param name="Code">Short code, unique within the plant.</param>
/// <param name="Name">Common name of the area.</param>
/// <param name="Description">Optional explanation of what the area covers.</param>
/// <param name="IsActive">Whether the area is currently active.</param>
/// <param name="CreatedOn">Instant the area was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record AreaResult(
    Guid Id,
    Guid PlantId,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
