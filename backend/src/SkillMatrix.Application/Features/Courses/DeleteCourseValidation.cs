using FluentValidation;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Validates the structure of a <see cref="DeleteCourseCommand" />.</summary>
public sealed class DeleteCourseValidation : AbstractValidator<DeleteCourseCommand>
{
    /// <summary>Creates the structural rules for hard-deleting a course.</summary>
    public DeleteCourseValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
