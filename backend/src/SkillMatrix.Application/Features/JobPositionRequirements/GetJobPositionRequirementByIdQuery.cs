using Mediator;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Reads one job position requirement by identifier.</summary>
/// <param name="Id">Identifier of the requirement.</param>
public sealed record GetJobPositionRequirementByIdQuery(Guid Id) : IQuery<JobPositionRequirementResult>;
