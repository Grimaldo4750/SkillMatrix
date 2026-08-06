using FluentValidation;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Validates <see cref="GetEmployeeByIdQuery" />.</summary>
public sealed class GetEmployeeByIdValidation : AbstractValidator<GetEmployeeByIdQuery>
{
    /// <summary>Creates the rules for reading one employee.</summary>
    public GetEmployeeByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
