using FluentValidation;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Validates the structure of an <see cref="ActivateSkillCoverageRequirementCommand" />.</summary>
public sealed class ActivateSkillCoverageRequirementValidation
    : AbstractValidator<ActivateSkillCoverageRequirementCommand>
{
    /// <summary>Creates the structural rules for reactivating a coverage requirement.</summary>
    public ActivateSkillCoverageRequirementValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
