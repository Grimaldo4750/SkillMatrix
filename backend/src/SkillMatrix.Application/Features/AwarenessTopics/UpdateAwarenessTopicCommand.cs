using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Replaces the writable fields of an awareness topic.</summary>
/// <param name="Id">Identifier of the topic.</param>
/// <param name="Code">Short code, unique across all topics.</param>
/// <param name="Name">Common name of the topic.</param>
/// <param name="Description">Explanation of what workers must be made aware of.</param>
/// <param name="AppliesToAllEmployees">Whether the topic reaches the whole workforce rather than named positions.</param>
/// <param name="JobPositionIds">Job positions the topic applies to. Required and non-empty when not applying to all.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateAwarenessTopicCommand(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool AppliesToAllEmployees,
    IReadOnlyList<Guid> JobPositionIds,
    byte[] RowVersion) : ICommand<AwarenessTopicResult>, ITenantScopedRequest;
