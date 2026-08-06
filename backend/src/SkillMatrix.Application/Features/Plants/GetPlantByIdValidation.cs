using FluentValidation;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>Validates <see cref="GetPlantByIdQuery" />.</summary>
public sealed class GetPlantByIdValidation : AbstractValidator<GetPlantByIdQuery>
{
    /// <summary>Creates the rules for reading one work centre.</summary>
    public GetPlantByIdValidation() =>
        RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
