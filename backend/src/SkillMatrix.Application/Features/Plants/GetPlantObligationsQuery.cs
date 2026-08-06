using Mediator;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>Asks which legal obligations currently apply to a plant.</summary>
/// <param name="PlantId">Identifier of the plant.</param>
public sealed record GetPlantObligationsQuery(Guid PlantId) : IQuery<PlantObligationsResult>;
