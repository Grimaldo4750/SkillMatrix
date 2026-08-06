using FluentValidation;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Validates the structure of a <see cref="DeactivateCourseSkillCommand" />.</summary>
public sealed class DeactivateCourseSkillValidation : AbstractValidator<DeactivateCourseSkillCommand>
{
    /// <summary>Creates the structural rules for deactivating a course-skill link.</summary>
    public DeactivateCourseSkillValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
