using FluentValidation;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Validates the structure of an <see cref="ActivateAreaCommand" />.</summary>
public sealed class ActivateAreaValidation : AbstractValidator<ActivateAreaCommand>
{
    /// <summary>Creates the structural rules for reactivating an area.</summary>
    public ActivateAreaValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
