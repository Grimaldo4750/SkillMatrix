using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.RiskProbabilityLevels;

/// <summary>Reads one probability level by identifier.</summary>
/// <param name="Id">Identifier of the level.</param>
public sealed record GetRiskProbabilityLevelByIdQuery(Guid Id) : IQuery<RiskProbabilityLevelResult>, ITenantScopedRequest;
