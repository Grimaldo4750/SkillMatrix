using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Creates an awareness topic.</summary>
/// <param name="Code">Short code, unique across all topics.</param>
/// <param name="Name">Common name of the topic.</param>
/// <param name="Description">Explanation of what workers must be made aware of.</param>
/// <param name="AppliesToAllEmployees">Whether the topic reaches the whole workforce rather than named positions.</param>
/// <param name="JobPositionIds">Job positions the topic applies to. Required and non-empty when not applying to all.</param>
public sealed record CreateAwarenessTopicCommand(
    string Code,
    string Name,
    string? Description,
    bool AppliesToAllEmployees,
    IReadOnlyList<Guid> JobPositionIds) : ICommand<AwarenessTopicResult>, ITenantScopedRequest;
