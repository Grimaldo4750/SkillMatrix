using FluentValidation;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Validates <see cref="GetProductionLineByIdQuery" />.</summary>
public sealed class GetProductionLineByIdValidation : AbstractValidator<GetProductionLineByIdQuery>
{
    /// <summary>Creates the rules for reading one production line.</summary>
    public GetProductionLineByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
