namespace SkillMatrix.Application.Features.Skills;

/// <summary>
/// One coverage requirement submitted alongside a new critical skill, in the same request that
/// creates it — at least one is required before the skill can exist at all.
/// </summary>
/// <param name="ProductionLineId">Identifier of the production line the requirement applies to.</param>
/// <param name="ShiftId">Identifier of the shift the requirement applies to.</param>
/// <param name="MinimumProficiency">Lowest ILUO proficiency that counts towards the requirement.</param>
/// <param name="MinimumQualifiedHeadcount">How many workers must reach the minimum proficiency.</param>
public sealed record CreateSkillCoverageRequirementInput(
    Guid ProductionLineId,
    Guid ShiftId,
    string MinimumProficiency,
    int MinimumQualifiedHeadcount);
