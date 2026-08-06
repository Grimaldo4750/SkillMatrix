using FluentValidation;

namespace SkillMatrix.Application.Features.RiskImpactLevels;

/// <summary>Validates the structure of an <see cref="UpdateRiskImpactLevelCommand" />.</summary>
public sealed class UpdateRiskImpactLevelValidation : AbstractValidator<UpdateRiskImpactLevelCommand>
{
    /// <summary>Creates the structural rules for replacing a impact level's wording.</summary>
    public UpdateRiskImpactLevelValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.riskImpactLevel.name.required")
            .MaximumLength(100).WithMessage("validation.riskImpactLevel.name.maxLength");
        RuleFor(command => command.Description).MaximumLength(500)
            .WithMessage("validation.riskImpactLevel.description.maxLength");
        RuleFor(command => command.ColorToken).NotEmpty().WithMessage("validation.riskImpactLevel.colorToken.required")
            .MaximumLength(64).WithMessage("validation.riskImpactLevel.colorToken.maxLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
