using FluentValidation;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>Validates the structure of a <see cref="DeactivateMixedCommissionCommand" />.</summary>
public sealed class DeactivateMixedCommissionValidation : AbstractValidator<DeactivateMixedCommissionCommand>
{
    /// <summary>Creates the structural rules for deactivating a mixed commission.</summary>
    public DeactivateMixedCommissionValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required")
            .Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
