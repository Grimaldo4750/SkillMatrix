using FluentValidation;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Validates the structure of an <see cref="ActivateCourseSkillCommand" />.</summary>
public sealed class ActivateCourseSkillValidation : AbstractValidator<ActivateCourseSkillCommand>
{
    /// <summary>Creates the structural rules for reactivating a course-skill link.</summary>
    public ActivateCourseSkillValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
