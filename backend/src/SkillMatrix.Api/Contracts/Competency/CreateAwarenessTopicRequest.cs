namespace SkillMatrix.Api.Contracts.Competency;

/// <summary>Body of a request to create an awareness topic.</summary>
public sealed class CreateAwarenessTopicRequest
{
    /// <summary>Short code, unique across all topics.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the topic.</summary>
    public required string Name { get; init; }

    /// <summary>Explanation of what workers must be made aware of.</summary>
    public string? Description { get; init; }

    /// <summary>Whether the topic reaches the whole workforce rather than named positions.</summary>
    public required bool AppliesToAllEmployees { get; init; }

    /// <summary>Job positions the topic applies to. Required and non-empty when not applying to all.</summary>
    public IReadOnlyList<Guid> JobPositionIds { get; init; } = [];
}
