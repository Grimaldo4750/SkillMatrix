namespace SkillMatrix.Api.Contracts.Competency;

/// <summary>Body of a request to replace the writable fields of a course-skill link.</summary>
public sealed class UpdateCourseSkillRequest
{
    /// <summary>Identifier of the granted skill.</summary>
    public required Guid SkillId { get; init; }

    /// <summary>Proficiency a passing participant is granted on the skill.</summary>
    public required string GrantedProficiency { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
