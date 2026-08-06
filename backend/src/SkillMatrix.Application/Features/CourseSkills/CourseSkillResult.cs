namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>A skill a course grants, as returned to a caller.</summary>
/// <param name="Id">Identifier of the link.</param>
/// <param name="CourseId">Identifier of the granting course.</param>
/// <param name="SkillId">Identifier of the granted skill.</param>
/// <param name="GrantedProficiency">Proficiency a passing participant is granted on the skill.</param>
/// <param name="IsActive">Whether the link is currently active.</param>
/// <param name="CreatedOn">Instant the link was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record CourseSkillResult(
    Guid Id,
    Guid CourseId,
    Guid SkillId,
    string GrantedProficiency,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
