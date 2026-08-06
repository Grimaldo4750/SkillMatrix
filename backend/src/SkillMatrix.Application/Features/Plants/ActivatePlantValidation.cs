using FluentValidation;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>Validates the structure of an <see cref="ActivatePlantCommand" />.</summary>
public sealed class ActivatePlantValidation : AbstractValidator<ActivatePlantCommand>
{
    /// <summary>Creates the structural rules for reactivating a work centre.</summary>
    public ActivatePlantValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
