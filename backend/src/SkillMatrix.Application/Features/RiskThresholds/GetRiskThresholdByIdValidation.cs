using FluentValidation;

namespace SkillMatrix.Application.Features.RiskThresholds;

/// <summary>Validates <see cref="GetRiskThresholdByIdQuery" />.</summary>
public sealed class GetRiskThresholdByIdValidation : AbstractValidator<GetRiskThresholdByIdQuery>
{
    /// <summary>Creates the rules for reading one score band.</summary>
    public GetRiskThresholdByIdValidation() =>
        RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
