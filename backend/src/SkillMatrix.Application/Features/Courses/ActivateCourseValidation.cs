using FluentValidation;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Validates the structure of an <see cref="ActivateCourseCommand" />.</summary>
public sealed class ActivateCourseValidation : AbstractValidator<ActivateCourseCommand>
{
    /// <summary>Creates the structural rules for reactivating a course.</summary>
    public ActivateCourseValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
