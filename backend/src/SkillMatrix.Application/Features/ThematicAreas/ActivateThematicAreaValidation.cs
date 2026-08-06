using FluentValidation;

namespace SkillMatrix.Application.Features.ThematicAreas;

/// <summary>Validates the structure of an <see cref="ActivateThematicAreaCommand" />.</summary>
public sealed class ActivateThematicAreaValidation : AbstractValidator<ActivateThematicAreaCommand>
{
    /// <summary>Creates the structural rules for reactivating a thematic area.</summary>
    public ActivateThematicAreaValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required")
            .Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
