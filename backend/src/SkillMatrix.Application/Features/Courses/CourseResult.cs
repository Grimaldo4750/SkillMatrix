namespace SkillMatrix.Application.Features.Courses;

/// <summary>A training offering, as returned to a caller.</summary>
/// <param name="Id">Identifier of the course.</param>
/// <param name="Code">Short code, unique across all courses.</param>
/// <param name="Name">Common name of the course, reproduced on the certificate.</param>
/// <param name="Description">Optional explanation of what the course covers.</param>
/// <param name="DurationHours">Length of the course in whole hours, reproduced on the certificate.</param>
/// <param name="Modality">How the course is delivered.</param>
/// <param name="ThematicAreaId">Identifier of the official thematic area the course falls under.</param>
/// <param name="SpecificOccupationId">Identifier of the official specific occupation the course targets.</param>
/// <param name="IsLegallyMandatory">Whether law or an official standard requires this course.</param>
/// <param name="ValidityMonths">How long the resulting qualification stays valid, in whole months, where it lapses.</param>
/// <param name="IsActive">Whether the course is currently active.</param>
/// <param name="CreatedOn">Instant the course was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record CourseResult(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    int DurationHours,
    string Modality,
    Guid ThematicAreaId,
    Guid SpecificOccupationId,
    bool IsLegallyMandatory,
    int? ValidityMonths,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
