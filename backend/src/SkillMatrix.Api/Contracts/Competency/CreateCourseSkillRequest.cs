namespace SkillMatrix.Api.Contracts.Competency;

/// <summary>Body of a request to link a skill to a course.</summary>
public sealed class CreateCourseSkillRequest
{
    /// <summary>Identifier of the granted skill.</summary>
    public required Guid SkillId { get; init; }

    /// <summary>Proficiency a passing participant is granted on the skill.</summary>
    public required string GrantedProficiency { get; init; }
}
