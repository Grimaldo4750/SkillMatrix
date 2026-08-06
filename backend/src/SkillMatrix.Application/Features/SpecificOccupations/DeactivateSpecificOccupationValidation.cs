using FluentValidation;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>Validates the structure of a <see cref="DeactivateSpecificOccupationCommand" />.</summary>
public sealed class DeactivateSpecificOccupationValidation : AbstractValidator<DeactivateSpecificOccupationCommand>
{
    /// <summary>Creates the structural rules for deactivating a specific occupation.</summary>
    public DeactivateSpecificOccupationValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required")
            .Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
