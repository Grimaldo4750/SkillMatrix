using Mediator;

namespace SkillMatrix.Application.Features.ThematicAreas;

/// <summary>Reads one official thematic area by identifier.</summary>
/// <param name="Id">Identifier of the thematic area.</param>
public sealed record GetThematicAreaByIdQuery(Guid Id) : IQuery<ThematicAreaResult>;
