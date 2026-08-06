using FluentValidation;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>Validates the structure of an <see cref="ActivateMixedCommissionCommand" />.</summary>
public sealed class ActivateMixedCommissionValidation : AbstractValidator<ActivateMixedCommissionCommand>
{
    /// <summary>Creates the structural rules for reactivating a mixed commission.</summary>
    public ActivateMixedCommissionValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required")
            .Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
