namespace SkillMatrix.Api.Contracts.Risk;

/// <summary>Body of a request to replace the whole set of risk thresholds atomically.</summary>
public sealed class ReplaceRiskThresholdsRequest
{
    /// <summary>The bands that replace the current set.</summary>
    public required IReadOnlyList<ReplaceRiskThresholdsRequestItem> Thresholds { get; init; }
}
