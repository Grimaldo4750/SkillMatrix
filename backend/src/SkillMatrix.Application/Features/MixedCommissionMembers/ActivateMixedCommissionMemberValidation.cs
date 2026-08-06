using FluentValidation;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Validates the structure of an <see cref="ActivateMixedCommissionMemberCommand" />.</summary>
public sealed class ActivateMixedCommissionMemberValidation : AbstractValidator<ActivateMixedCommissionMemberCommand>
{
    /// <summary>Creates the structural rules for reactivating a mixed commission member.</summary>
    public ActivateMixedCommissionMemberValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required")
            .Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
