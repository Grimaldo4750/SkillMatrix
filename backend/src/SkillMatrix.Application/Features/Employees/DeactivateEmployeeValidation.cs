using FluentValidation;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Validates the structure of a <see cref="DeactivateEmployeeCommand" />.</summary>
public sealed class DeactivateEmployeeValidation : AbstractValidator<DeactivateEmployeeCommand>
{
    /// <summary>Creates the structural rules for deactivating an employee.</summary>
    public DeactivateEmployeeValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
