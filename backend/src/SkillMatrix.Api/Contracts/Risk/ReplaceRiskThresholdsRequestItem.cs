namespace SkillMatrix.Api.Contracts.Risk;

/// <summary>One band submitted as part of a whole-set replacement of the risk thresholds.</summary>
public sealed class ReplaceRiskThresholdsRequestItem
{
    /// <summary>Lowest score the band covers.</summary>
    public required int MinimumScore { get; init; }

    /// <summary>Highest score the band covers.</summary>
    public required int MaximumScore { get; init; }

    /// <summary>Name of the risk level the band resolves to.</summary>
    public required string RiskLevelName { get; init; }

    /// <summary>Design-system colour token used to render the band.</summary>
    public required string ColorToken { get; init; }
}
