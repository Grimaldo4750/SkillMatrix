using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.RiskProbabilityLevels;

/// <summary>Lists the five probability levels of the risk matrix, in ascending order of value.</summary>
public sealed record GetRiskProbabilityLevelsQuery : IQuery<PagedPayload<RiskProbabilityLevelResult>>, ITenantScopedRequest;
