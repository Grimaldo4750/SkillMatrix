using FluentValidation;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Validates the structure of a <see cref="DeactivateSkillCoverageRequirementCommand" />.</summary>
public sealed class DeactivateSkillCoverageRequirementValidation
    : AbstractValidator<DeactivateSkillCoverageRequirementCommand>
{
    /// <summary>Creates the structural rules for deactivating a coverage requirement.</summary>
    public DeactivateSkillCoverageRequirementValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
