namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>The minimum staffing a skill requires on a line and shift, as returned to a caller.</summary>
/// <param name="Id">Identifier of the requirement.</param>
/// <param name="SkillId">Identifier of the constrained skill.</param>
/// <param name="ProductionLineId">Identifier of the production line the requirement applies to.</param>
/// <param name="ShiftId">Identifier of the shift the requirement applies to.</param>
/// <param name="MinimumProficiency">Lowest ILUO proficiency that counts towards the requirement.</param>
/// <param name="MinimumQualifiedHeadcount">How many workers must reach the minimum proficiency.</param>
/// <param name="IsActive">Whether the requirement is currently active.</param>
/// <param name="CreatedOn">Instant the requirement was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record SkillCoverageRequirementResult(
    Guid Id,
    Guid SkillId,
    Guid ProductionLineId,
    Guid ShiftId,
    string MinimumProficiency,
    int MinimumQualifiedHeadcount,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
