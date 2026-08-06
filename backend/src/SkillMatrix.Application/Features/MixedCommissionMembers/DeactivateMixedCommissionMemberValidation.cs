using FluentValidation;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Validates the structure of a <see cref="DeactivateMixedCommissionMemberCommand" />.</summary>
public sealed class DeactivateMixedCommissionMemberValidation : AbstractValidator<DeactivateMixedCommissionMemberCommand>
{
    /// <summary>Creates the structural rules for deactivating a mixed commission member.</summary>
    public DeactivateMixedCommissionMemberValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required")
            .Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
