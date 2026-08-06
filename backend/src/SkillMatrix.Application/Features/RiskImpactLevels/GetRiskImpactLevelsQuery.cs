using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.RiskImpactLevels;

/// <summary>Lists the five impact levels of the risk matrix, in ascending order of value.</summary>
public sealed record GetRiskImpactLevelsQuery : IQuery<PagedPayload<RiskImpactLevelResult>>, ITenantScopedRequest;
