namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>A skill a job position level requires, as returned to a caller.</summary>
/// <param name="Id">Identifier of the requirement.</param>
/// <param name="JobPositionLevelId">Identifier of the job position level the requirement belongs to.</param>
/// <param name="SkillId">Identifier of the required skill.</param>
/// <param name="MinimumProficiency">Lowest proficiency that satisfies the requirement.</param>
/// <param name="IsMandatory">Whether the requirement must be met rather than merely preferred.</param>
/// <param name="IsActive">Whether the requirement is currently active.</param>
/// <param name="CreatedOn">Instant the requirement was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record JobPositionRequirementResult(
    Guid Id,
    Guid JobPositionLevelId,
    Guid SkillId,
    string MinimumProficiency,
    bool IsMandatory,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
