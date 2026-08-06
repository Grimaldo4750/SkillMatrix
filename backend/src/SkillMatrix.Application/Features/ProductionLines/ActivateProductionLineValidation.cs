using FluentValidation;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Validates the structure of an <see cref="ActivateProductionLineCommand" />.</summary>
public sealed class ActivateProductionLineValidation : AbstractValidator<ActivateProductionLineCommand>
{
    /// <summary>Creates the structural rules for reactivating a production line.</summary>
    public ActivateProductionLineValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
