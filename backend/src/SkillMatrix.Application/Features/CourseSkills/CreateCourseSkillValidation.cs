using FluentValidation;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Validates the structure of a <see cref="CreateCourseSkillCommand" />.</summary>
public sealed class CreateCourseSkillValidation : AbstractValidator<CreateCourseSkillCommand>
{
    /// <summary>Creates the structural rules for a new course-skill link.</summary>
    /// <param name="courses">Used to confirm the referenced course exists.</param>
    /// <param name="skills">Used to confirm the referenced skill exists.</param>
    public CreateCourseSkillValidation(ICourseRepository courses, ISkillRepository skills)
    {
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
