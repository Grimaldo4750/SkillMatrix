namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>A grouping of related skills, as returned to a caller.</summary>
/// <param name="Id">Identifier of the category.</param>
/// <param name="Code">Short code that identifies the category, unique across all categories.</param>
/// <param name="Name">Common name of the category.</param>
/// <param name="Description">Optional explanation of what the category groups.</param>
/// <param name="IsActive">Whether the category is currently active.</param>
/// <param name="CreatedOn">Instant the category was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record SkillCategoryResult(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
