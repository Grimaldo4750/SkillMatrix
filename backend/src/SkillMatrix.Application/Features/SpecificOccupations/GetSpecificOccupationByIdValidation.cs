using FluentValidation;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>Validates <see cref="GetSpecificOccupationByIdQuery" />.</summary>
public sealed class GetSpecificOccupationByIdValidation : AbstractValidator<GetSpecificOccupationByIdQuery>
{
    /// <summary>Creates the rules for reading one official specific occupation.</summary>
    public GetSpecificOccupationByIdValidation() =>
        RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
