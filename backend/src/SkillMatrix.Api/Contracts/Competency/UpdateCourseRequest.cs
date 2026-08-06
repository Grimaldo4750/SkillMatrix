namespace SkillMatrix.Api.Contracts.Competency;

/// <summary>Body of a request to replace the writable fields of a training course.</summary>
public sealed class UpdateCourseRequest
{
    /// <summary>Short code, unique across all courses.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the course, reproduced on the certificate.</summary>
    public required string Name { get; init; }

    /// <summary>Optional explanation of what the course covers.</summary>
    public string? Description { get; init; }

    /// <summary>Length of the course in whole hours, reproduced on the certificate.</summary>
    public required int DurationHours { get; init; }

    /// <summary>How the course is delivered.</summary>
    public required string Modality { get; init; }

    /// <summary>Identifier of the official thematic area the course falls under.</summary>
    public required Guid ThematicAreaId { get; init; }

    /// <summary>Identifier of the official specific occupation the course targets.</summary>
    public required Guid SpecificOccupationId { get; init; }

    /// <summary>Whether law or an official standard requires this course.</summary>
    public required bool IsLegallyMandatory { get; init; }

    /// <summary>How long the resulting qualification stays valid, in whole months, where it lapses.</summary>
    public int? ValidityMonths { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
