namespace SkillMatrix.Api.Contracts.Competency;

/// <summary>Body of a request to add a required skill to a job position level.</summary>
public sealed class CreateJobPositionRequirementRequest
{
    /// <summary>Identifier of the required skill.</summary>
    public required Guid SkillId { get; init; }

    /// <summary>Lowest proficiency that satisfies the requirement.</summary>
    public required string MinimumProficiency { get; init; }

    /// <summary>Whether the requirement must be met rather than merely preferred.</summary>
    public required bool IsMandatory { get; init; }
}
