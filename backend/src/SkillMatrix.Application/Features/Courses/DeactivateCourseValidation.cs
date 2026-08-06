using FluentValidation;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Validates the structure of a <see cref="DeactivateCourseCommand" />.</summary>
public sealed class DeactivateCourseValidation : AbstractValidator<DeactivateCourseCommand>
{
    /// <summary>Creates the structural rules for deactivating a course.</summary>
    public DeactivateCourseValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
