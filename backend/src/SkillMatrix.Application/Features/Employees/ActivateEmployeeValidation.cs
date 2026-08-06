using FluentValidation;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Validates the structure of an <see cref="ActivateEmployeeCommand" />.</summary>
public sealed class ActivateEmployeeValidation : AbstractValidator<ActivateEmployeeCommand>
{
    /// <summary>Creates the structural rules for reactivating an employee.</summary>
    public ActivateEmployeeValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
