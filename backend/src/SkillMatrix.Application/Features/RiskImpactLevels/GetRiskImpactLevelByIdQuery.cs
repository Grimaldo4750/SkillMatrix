using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.RiskImpactLevels;

/// <summary>Reads one impact level by identifier.</summary>
/// <param name="Id">Identifier of the level.</param>
public sealed record GetRiskImpactLevelByIdQuery(Guid Id) : IQuery<RiskImpactLevelResult>, ITenantScopedRequest;
