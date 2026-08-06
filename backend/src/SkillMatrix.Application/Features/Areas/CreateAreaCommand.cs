using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Creates an area of a work centre.</summary>
/// <param name="PlantId">Identifier of the plant the area belongs to.</param>
/// <param name="Code">Short code, unique within the plant.</param>
/// <param name="Name">Common name of the area.</param>
/// <param name="Description">Optional explanation of what the area covers.</param>
public sealed record CreateAreaCommand(Guid PlantId, string Code, string Name, string? Description)
    : ICommand<AreaResult>, ITenantScopedRequest;
