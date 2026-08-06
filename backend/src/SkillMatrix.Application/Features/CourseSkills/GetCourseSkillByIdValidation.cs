using FluentValidation;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Validates <see cref="GetCourseSkillByIdQuery" />.</summary>
public sealed class GetCourseSkillByIdValidation : AbstractValidator<GetCourseSkillByIdQuery>
{
    /// <summary>Creates the rules for reading one course-skill link.</summary>
    public GetCourseSkillByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
