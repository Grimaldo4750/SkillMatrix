namespace SkillMatrix.Api.Contracts.Organization;

/// <summary>Body of a request to replace the writable fields of a job position level.</summary>
public sealed class UpdateJobPositionLevelRequest
{
    /// <summary>Identifier of the job position the level belongs to.</summary>
    public required Guid JobPositionId { get; init; }

    /// <summary>Short code, unique within the job position.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the level.</summary>
    public required string Name { get; init; }

    /// <summary>Progression order within the job position. Unique within it, greater than zero.</summary>
    public required int Ordinal { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
