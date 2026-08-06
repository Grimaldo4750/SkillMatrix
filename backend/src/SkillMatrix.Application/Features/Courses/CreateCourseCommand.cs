using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Creates a training course.</summary>
/// <param name="Code">Short code, unique across all courses.</param>
/// <param name="Name">Common name of the course, reproduced on the certificate.</param>
/// <param name="Description">Optional explanation of what the course covers.</param>
/// <param name="DurationHours">Length of the course in whole hours, reproduced on the certificate.</param>
/// <param name="Modality">How the course is delivered.</param>
/// <param name="ThematicAreaId">Identifier of the official thematic area the course falls under.</param>
/// <param name="SpecificOccupationId">Identifier of the official specific occupation the course targets.</param>
/// <param name="IsLegallyMandatory">Whether law or an official standard requires this course.</param>
/// <param name="ValidityMonths">How long the resulting qualification stays valid, in whole months, where it lapses.</param>
public sealed record CreateCourseCommand(
    string Code,
    string Name,
    string? Description,
    int DurationHours,
    string Modality,
    Guid ThematicAreaId,
    Guid SpecificOccupationId,
    bool IsLegallyMandatory,
    int? ValidityMonths) : ICommand<CourseResult>, ITenantScopedRequest;
