namespace SkillMatrix.Application.Features.Plants;

/// <summary>The legal obligation set currently applicable to a plant, derived from headcount.</summary>
/// <param name="ActiveHeadcount">Current count of active employees assigned to the plant.</param>
/// <param name="MixedCommissionRequired">Whether the Mixed Commission obligation applies.</param>
/// <param name="Nom035ObligationSet">One of <c>Basic</c>, <c>Intermediate</c>, or <c>Full</c>.</param>
public sealed record PlantObligationsResult(
    int ActiveHeadcount,
    bool MixedCommissionRequired,
    string Nom035ObligationSet);
