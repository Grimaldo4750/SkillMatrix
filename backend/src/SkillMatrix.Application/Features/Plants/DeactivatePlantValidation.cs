using FluentValidation;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>Validates the structure of a <see cref="DeactivatePlantCommand" />.</summary>
public sealed class DeactivatePlantValidation : AbstractValidator<DeactivatePlantCommand>
{
    /// <summary>Creates the structural rules for deactivating a work centre.</summary>
    public DeactivatePlantValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
