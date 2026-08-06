namespace SkillMatrix.Application.Features.RiskMatrix;

/// <summary>How many rows of each kind an organization's matrix now holds.</summary>
/// <param name="ProbabilityLevels">Number of probability levels created.</param>
/// <param name="ImpactLevels">Number of impact levels created.</param>
/// <param name="Thresholds">Number of score bands created.</param>
public sealed record RiskMatrixResult(int ProbabilityLevels, int ImpactLevels, int Thresholds);
