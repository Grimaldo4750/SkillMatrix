using FluentValidation;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Validates the structure of a <see cref="TerminateEmployeeCommand" />.</summary>
public sealed class TerminateEmployeeValidation : AbstractValidator<TerminateEmployeeCommand>
{
    /// <summary>Creates the structural rules for terminating an employee.</summary>
    public TerminateEmployeeValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.TerminationDate).NotEmpty().WithMessage("validation.employee.terminationDate.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
