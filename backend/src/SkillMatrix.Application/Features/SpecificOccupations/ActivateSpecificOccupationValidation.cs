using FluentValidation;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>Validates the structure of an <see cref="ActivateSpecificOccupationCommand" />.</summary>
public sealed class ActivateSpecificOccupationValidation : AbstractValidator<ActivateSpecificOccupationCommand>
{
    /// <summary>Creates the structural rules for reactivating a specific occupation.</summary>
    public ActivateSpecificOccupationValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required")
            .Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
