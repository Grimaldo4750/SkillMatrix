using FluentValidation;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Validates the structure of a <see cref="DeactivateProductionLineCommand" />.</summary>
public sealed class DeactivateProductionLineValidation : AbstractValidator<DeactivateProductionLineCommand>
{
    /// <summary>Creates the structural rules for deactivating a production line.</summary>
    public DeactivateProductionLineValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
