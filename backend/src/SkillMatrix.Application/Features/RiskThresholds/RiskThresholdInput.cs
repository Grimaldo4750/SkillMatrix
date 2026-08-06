namespace SkillMatrix.Application.Features.RiskThresholds;

/// <summary>One band submitted as part of a whole-set replacement of the risk thresholds.</summary>
/// <param name="MinimumScore">Lowest score the band covers.</param>
/// <param name="MaximumScore">Highest score the band covers.</param>
/// <param name="RiskLevelName">Name of the risk level the band resolves to.</param>
/// <param name="ColorToken">Design-system colour token used to render the band.</param>
public sealed record RiskThresholdInput(int MinimumScore, int MaximumScore, string RiskLevelName, string ColorToken);
