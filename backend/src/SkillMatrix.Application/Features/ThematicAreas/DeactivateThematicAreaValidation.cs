using FluentValidation;

namespace SkillMatrix.Application.Features.ThematicAreas;

/// <summary>Validates the structure of a <see cref="DeactivateThematicAreaCommand" />.</summary>
public sealed class DeactivateThematicAreaValidation : AbstractValidator<DeactivateThematicAreaCommand>
{
    /// <summary>Creates the structural rules for deactivating a thematic area.</summary>
    public DeactivateThematicAreaValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required")
            .Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
