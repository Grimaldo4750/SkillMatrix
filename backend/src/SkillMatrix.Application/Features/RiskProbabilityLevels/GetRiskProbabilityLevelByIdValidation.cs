using FluentValidation;

namespace SkillMatrix.Application.Features.RiskProbabilityLevels;

/// <summary>Validates <see cref="GetRiskProbabilityLevelByIdQuery" />.</summary>
public sealed class GetRiskProbabilityLevelByIdValidation : AbstractValidator<GetRiskProbabilityLevelByIdQuery>
{
    /// <summary>Creates the rules for reading one probability level.</summary>
    public GetRiskProbabilityLevelByIdValidation() =>
        RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
