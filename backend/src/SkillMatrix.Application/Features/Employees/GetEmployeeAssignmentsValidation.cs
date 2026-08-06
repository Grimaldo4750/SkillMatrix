using FluentValidation;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Validates <see cref="GetEmployeeAssignmentsQuery" />.</summary>
public sealed class GetEmployeeAssignmentsValidation : AbstractValidator<GetEmployeeAssignmentsQuery>
{
    /// <summary>Creates the rules for reading an employee's assignment history.</summary>
    public GetEmployeeAssignmentsValidation() => RuleFor(query => query.EmployeeId).NotEmpty().WithMessage("validation.catalog.parentId.required");
}
