namespace SkillMatrix.Api.Contracts.Organization;

/// <summary>
/// Body of a request to add a level to a job position. The job position itself comes from the
/// nested route, not from this body.
/// </summary>
public sealed class CreateJobPositionLevelRequest
{
    /// <summary>Short code, unique within the job position.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the level.</summary>
    public required string Name { get; init; }

    /// <summary>Progression order within the job position. Unique within it, greater than zero.</summary>
    public required int Ordinal { get; init; }
}
