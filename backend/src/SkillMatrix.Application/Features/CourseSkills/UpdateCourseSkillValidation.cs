using FluentValidation;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Validates the structure of an <see cref="UpdateCourseSkillCommand" />.</summary>
public sealed class UpdateCourseSkillValidation : AbstractValidator<UpdateCourseSkillCommand>
{
    /// <summary>Creates the structural rules for replacing a course-skill link.</summary>
    /// <param name="courses">Used to confirm the referenced course exists.</param>
    /// <param name="skills">Used to confirm the referenced skill exists.</param>
    public UpdateCourseSkillValidation(ICourseRepository courses, ISkillRepository skills)
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");

        RuleFor(command => command.CourseId)
            .NotEmpty().WithMessage("validation.courseSkill.courseId.required")
            .MustAsync((id, cancellationToken) => courses.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.courseSkill.courseId.notFound");

        RuleFor(command => command.SkillId)
            .NotEmpty().WithMessage("validation.courseSkill.skillId.required")
            .MustAsync((id, cancellationToken) => skills.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.courseSkill.skillId.notFound");

        RuleFor(command => command.GrantedProficiency)
            .Must(ProficiencyLevels.IsKnown)
            .WithMessage("validation.courseSkill.grantedProficiency.unknown");
    }
}
