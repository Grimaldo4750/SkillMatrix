using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.RiskThresholds;

/// <summary>
/// Replaces the whole set of risk thresholds atomically. The submitted bands must cover every
/// score from 1 to 25 with no gap and no overlap.
/// </summary>
/// <param name="Thresholds">The bands that replace the current set.</param>
public sealed record ReplaceRiskThresholdsCommand(IReadOnlyList<RiskThresholdInput> Thresholds)
    : ICommand<IReadOnlyList<RiskThresholdResult>>, ITenantScopedRequest;
