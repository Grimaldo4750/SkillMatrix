using FluentValidation;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Validates the structure of an <see cref="ActivateShiftCommand" />.</summary>
public sealed class ActivateShiftValidation : AbstractValidator<ActivateShiftCommand>
{
    /// <summary>Creates the structural rules for reactivating a shift.</summary>
    public ActivateShiftValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
