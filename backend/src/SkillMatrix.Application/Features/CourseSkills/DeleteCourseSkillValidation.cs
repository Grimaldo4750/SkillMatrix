using FluentValidation;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Validates the structure of a <see cref="DeleteCourseSkillCommand" />.</summary>
public sealed class DeleteCourseSkillValidation : AbstractValidator<DeleteCourseSkillCommand>
{
    /// <summary>Creates the structural rules for hard-deleting a course-skill link.</summary>
    public DeleteCourseSkillValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
