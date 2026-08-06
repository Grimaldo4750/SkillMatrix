using FluentValidation;

namespace SkillMatrix.Application.Features.RiskProbabilityLevels;

/// <summary>Validates the structure of an <see cref="UpdateRiskProbabilityLevelCommand" />.</summary>
public sealed class UpdateRiskProbabilityLevelValidation : AbstractValidator<UpdateRiskProbabilityLevelCommand>
{
    /// <summary>Creates the structural rules for replacing a probability level's wording.</summary>
    public UpdateRiskProbabilityLevelValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.riskProbabilityLevel.name.required")
            .MaximumLength(100).WithMessage("validation.riskProbabilityLevel.name.maxLength");
        RuleFor(command => command.Description).MaximumLength(500)
            .WithMessage("validation.riskProbabilityLevel.description.maxLength");
        RuleFor(command => command.ColorToken).NotEmpty().WithMessage("validation.riskProbabilityLevel.colorToken.required")
            .MaximumLength(64).WithMessage("validation.riskProbabilityLevel.colorToken.maxLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
