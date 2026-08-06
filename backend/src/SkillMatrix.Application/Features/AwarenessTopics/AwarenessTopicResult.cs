namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>A subject workers must be made aware of, as returned to a caller.</summary>
/// <param name="Id">Identifier of the topic.</param>
/// <param name="Code">Short code, unique across all topics.</param>
/// <param name="Name">Common name of the topic.</param>
/// <param name="Description">Explanation of what workers must be made aware of.</param>
/// <param name="AppliesToAllEmployees">Whether the topic reaches the whole workforce rather than named positions.</param>
/// <param name="JobPositionIds">Job positions the topic applies to, when it does not reach the whole workforce.</param>
/// <param name="IsActive">Whether the topic is currently active.</param>
/// <param name="CreatedOn">Instant the topic was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record AwarenessTopicResult(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool AppliesToAllEmployees,
    IReadOnlyList<Guid> JobPositionIds,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
