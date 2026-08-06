using FluentValidation;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Validates the structure of an <see cref="ActivateDepartmentCommand" />.</summary>
public sealed class ActivateDepartmentValidation : AbstractValidator<ActivateDepartmentCommand>
{
    /// <summary>Creates the structural rules for reactivating a department.</summary>
    public ActivateDepartmentValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
