using FluentValidation;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>Validates <see cref="GetPlantObligationsQuery" />.</summary>
public sealed class GetPlantObligationsValidation : AbstractValidator<GetPlantObligationsQuery>
{
    /// <summary>Creates the rules for resolving a plant's obligations.</summary>
    public GetPlantObligationsValidation() =>
        RuleFor(query => query.PlantId).NotEmpty().WithMessage("validation.catalog.parentId.required");
}
