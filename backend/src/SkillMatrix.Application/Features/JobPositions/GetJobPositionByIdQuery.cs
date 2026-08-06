using Mediator;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Reads one job position by identifier.</summary>
/// <param name="Id">Identifier of the job position.</param>
public sealed record GetJobPositionByIdQuery(Guid Id) : IQuery<JobPositionResult>;
