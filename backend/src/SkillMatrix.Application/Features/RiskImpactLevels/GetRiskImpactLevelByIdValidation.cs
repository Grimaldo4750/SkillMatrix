using FluentValidation;

namespace SkillMatrix.Application.Features.RiskImpactLevels;

/// <summary>Validates <see cref="GetRiskImpactLevelByIdQuery" />.</summary>
public sealed class GetRiskImpactLevelByIdValidation : AbstractValidator<GetRiskImpactLevelByIdQuery>
{
    /// <summary>Creates the rules for reading one impact level.</summary>
    public GetRiskImpactLevelByIdValidation() =>
        RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
