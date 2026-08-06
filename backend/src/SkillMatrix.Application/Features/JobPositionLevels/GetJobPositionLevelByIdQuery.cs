using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Reads one job position level by identifier.</summary>
/// <param name="Id">Identifier of the level.</param>
public sealed record GetJobPositionLevelByIdQuery(Guid Id) : IQuery<JobPositionLevelResult>, ITenantScopedRequest;
