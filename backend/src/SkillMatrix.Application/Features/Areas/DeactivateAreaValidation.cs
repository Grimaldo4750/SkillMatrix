using FluentValidation;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Validates the structure of a <see cref="DeactivateAreaCommand" />.</summary>
public sealed class DeactivateAreaValidation : AbstractValidator<DeactivateAreaCommand>
{
    /// <summary>Creates the structural rules for deactivating an area.</summary>
    public DeactivateAreaValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
