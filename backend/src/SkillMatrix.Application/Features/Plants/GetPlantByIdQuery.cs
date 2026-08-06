using Mediator;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>Reads one work centre by identifier.</summary>
/// <param name="Id">Identifier of the plant.</param>
public sealed record GetPlantByIdQuery(Guid Id) : IQuery<PlantResult>;
