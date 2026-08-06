namespace SkillMatrix.Api.Contracts.Organization;

/// <summary>Body of a request to create a job position.</summary>
public sealed class CreateJobPositionRequest
{
    /// <summary>Identifier of the department the job position belongs to.</summary>
    public required Guid DepartmentId { get; init; }

    /// <summary>Short code, unique within the department.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the job position.</summary>
    public required string Name { get; init; }

    /// <summary>Optional explanation of the responsibilities it carries.</summary>
    public string? Description { get; init; }
}
