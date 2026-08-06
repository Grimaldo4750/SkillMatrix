using FluentValidation;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Validates the structure of a <see cref="DeactivateShiftCommand" />.</summary>
public sealed class DeactivateShiftValidation : AbstractValidator<DeactivateShiftCommand>
{
    /// <summary>Creates the structural rules for deactivating a shift.</summary>
    public DeactivateShiftValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
