using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.RiskThresholds;

/// <summary>Lists the score bands of the risk matrix, in ascending order of minimum score.</summary>
public sealed record GetRiskThresholdsQuery : IQuery<PagedPayload<RiskThresholdResult>>, ITenantScopedRequest;
