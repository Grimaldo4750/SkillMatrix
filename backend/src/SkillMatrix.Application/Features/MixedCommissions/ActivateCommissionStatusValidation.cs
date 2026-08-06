using FluentValidation;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>Validates the structure of an <see cref="ActivateCommissionStatusCommand" />.</summary>
public sealed class ActivateCommissionStatusValidation : AbstractValidator<ActivateCommissionStatusCommand>
{
    /// <summary>Creates the structural rules for activating a commission.</summary>
    public ActivateCommissionStatusValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required")
            .Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
