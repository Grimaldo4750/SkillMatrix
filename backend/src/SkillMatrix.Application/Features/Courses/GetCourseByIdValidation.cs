using FluentValidation;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Validates <see cref="GetCourseByIdQuery" />.</summary>
public sealed class GetCourseByIdValidation : AbstractValidator<GetCourseByIdQuery>
{
    /// <summary>Creates the rules for reading one course.</summary>
    public GetCourseByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
