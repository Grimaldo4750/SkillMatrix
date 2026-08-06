namespace SkillMatrix.Api.Contracts.Competency;

/// <summary>Body of a request to replace the writable fields of a coverage requirement.</summary>
public sealed class UpdateSkillCoverageRequirementRequest
{
    /// <summary>Identifier of the production line the requirement applies to.</summary>
    public required Guid ProductionLineId { get; init; }

    /// <summary>Identifier of the shift the requirement applies to.</summary>
    public required Guid ShiftId { get; init; }

    /// <summary>Lowest ILUO proficiency that counts towards the requirement.</summary>
    public required string MinimumProficiency { get; init; }

    /// <summary>How many workers must reach the minimum proficiency.</summary>
    public required int MinimumQualifiedHeadcount { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
