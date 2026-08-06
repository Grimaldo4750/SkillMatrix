using FluentValidation;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Validates the structure of an <see cref="UpdateCourseCommand" />.</summary>
public sealed class UpdateCourseValidation : AbstractValidator<UpdateCourseCommand>
{
    /// <summary>Creates the structural rules for replacing a course.</summary>
    /// <param name="thematicAreas">Used to confirm the referenced thematic area exists and is active.</param>
    /// <param name="specificOccupations">Used to confirm the referenced specific occupation exists and is active.</param>
    public UpdateCourseValidation(
        IThematicAreaRepository thematicAreas,
        ISpecificOccupationRepository specificOccupations)
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.course.code.required").MaximumLength(32).WithMessage("validation.course.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.course.name.required").MaximumLength(200).WithMessage("validation.course.name.maxLength");
        RuleFor(command => command.Description).MaximumLength(1000).WithMessage("validation.course.description.maxLength");
        RuleFor(command => command.DurationHours).GreaterThan(0)
            .WithMessage("validation.course.durationHours.mustBePositive");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");

        RuleFor(command => command.Modality)
            .Must(CourseModalities.IsKnown)
            .WithMessage("validation.course.modality.unknown");

        RuleFor(command => command.ValidityMonths)
            .GreaterThan(0)
            .When(command => command.ValidityMonths is not null)
            .WithMessage("validation.course.validityMonths.mustBePositive");

        RuleFor(command => command.ThematicAreaId)
            .NotEmpty().WithMessage("validation.course.thematicAreaId.required")
            .MustAsync(async (id, cancellationToken) =>
                await thematicAreas.GetByIdAsync(id, cancellationToken) is { IsActive: true })
            .WithMessage("validation.course.thematicAreaId.notFoundOrInactive");

        RuleFor(command => command.SpecificOccupationId)
            .NotEmpty().WithMessage("validation.course.specificOccupationId.required")
            .MustAsync(async (id, cancellationToken) =>
                await specificOccupations.GetByIdAsync(id, cancellationToken) is { IsActive: true })
            .WithMessage("validation.course.specificOccupationId.notFoundOrInactive");
    }
}
