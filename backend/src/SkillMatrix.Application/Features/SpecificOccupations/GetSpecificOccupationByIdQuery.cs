using Mediator;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>Reads one official specific occupation by identifier.</summary>
/// <param name="Id">Identifier of the specific occupation.</param>
public sealed record GetSpecificOccupationByIdQuery(Guid Id) : IQuery<SpecificOccupationResult>;
