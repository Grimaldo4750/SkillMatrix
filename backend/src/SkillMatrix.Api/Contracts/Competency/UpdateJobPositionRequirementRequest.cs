namespace SkillMatrix.Api.Contracts.Competency;

/// <summary>Body of a request to replace the writable fields of a job position requirement.</summary>
public sealed class UpdateJobPositionRequirementRequest
{
    /// <summary>Identifier of the required skill.</summary>
    public required Guid SkillId { get; init; }

    /// <summary>Lowest proficiency that satisfies the requirement.</summary>
    public required string MinimumProficiency { get; init; }

    /// <summary>Whether the requirement must be met rather than merely preferred.</summary>
    public required bool IsMandatory { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
