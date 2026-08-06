using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Replaces the writable fields of an area.</summary>
/// <param name="Id">Identifier of the area.</param>
/// <param name="PlantId">Identifier of the plant the area belongs to.</param>
/// <param name="Code">Short code, unique within the plant.</param>
/// <param name="Name">Common name of the area.</param>
/// <param name="Description">Optional explanation of what the area covers.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateAreaCommand(
    Guid Id,
    Guid PlantId,
    string Code,
    string Name,
    string? Description,
    byte[] RowVersion) : ICommand<AreaResult>, ITenantScopedRequest;
