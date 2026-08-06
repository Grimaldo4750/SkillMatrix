using FluentValidation;

namespace SkillMatrix.Application.Features.RiskThresholds;

/// <summary>
/// Validates that the submitted set of risk thresholds covers every score from 1 to 25 exactly
/// once — no gap, no overlap — naming the offending range on failure.
/// </summary>
public sealed class ReplaceRiskThresholdsValidation : AbstractValidator<ReplaceRiskThresholdsCommand>
{
    private const int LowestScore = 1;
    private const int HighestScore = 25;

    /// <summary>Creates the rules for a whole-set replacement of the risk thresholds.</summary>
    public ReplaceRiskThresholdsValidation()
    {
        RuleFor(command => command.Thresholds)
            .NotEmpty()
            .WithMessage("validation.riskThreshold.thresholds.required");

        RuleForEach(command => command.Thresholds)
            .Must(threshold => threshold.MinimumScore <= threshold.MaximumScore)
            .WithMessage("validation.riskThreshold.thresholds.invalidRange");

        RuleFor(command => command.Thresholds)
            .Must(HaveNoOverlap)
            .WithMessage("error.riskThreshold.overlappingScoreRange")
            .When(command => command.Thresholds.All(threshold => threshold.MinimumScore <= threshold.MaximumScore));

        RuleFor(command => command.Thresholds)
            .Must(CoverEveryScoreWithNoGap)
            .WithMessage("error.riskThreshold.uncoveredScoreRange")
            .When(command => command.Thresholds.All(threshold => threshold.MinimumScore <= threshold.MaximumScore)
                && HaveNoOverlap(command.Thresholds));
    }

    private static bool HaveNoOverlap(IReadOnlyList<RiskThresholdInput> thresholds)
    {
        var ordered = thresholds.OrderBy(threshold => threshold.MinimumScore).ToList();

        for (var i = 1; i < ordered.Count; i++)
        {
            if (ordered[i].MinimumScore <= ordered[i - 1].MaximumScore)
            {
                return false;
            }
        }

        return true;
    }

    private static bool CoverEveryScoreWithNoGap(IReadOnlyList<RiskThresholdInput> thresholds)
    {
        var ordered = thresholds.OrderBy(threshold => threshold.MinimumScore).ToList();

        if (ordered.Count == 0 || ordered[0].MinimumScore != LowestScore || ordered[^1].MaximumScore != HighestScore)
        {
            return false;
        }

        for (var i = 1; i < ordered.Count; i++)
        {
            if (ordered[i].MinimumScore != ordered[i - 1].MaximumScore + 1)
            {
                return false;
            }
        }

        return true;
    }
}
