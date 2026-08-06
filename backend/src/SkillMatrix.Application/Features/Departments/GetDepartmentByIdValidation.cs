using FluentValidation;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Validates <see cref="GetDepartmentByIdQuery" />.</summary>
public sealed class GetDepartmentByIdValidation : AbstractValidator<GetDepartmentByIdQuery>
{
    /// <summary>Creates the rules for reading one department.</summary>
    public GetDepartmentByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
