using FluentValidation;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Validates the structure of a <see cref="DeleteProductionLineCommand" />.</summary>
public sealed class DeleteProductionLineValidation : AbstractValidator<DeleteProductionLineCommand>
{
    /// <summary>Creates the structural rules for hard-deleting a production line.</summary>
    public DeleteProductionLineValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
