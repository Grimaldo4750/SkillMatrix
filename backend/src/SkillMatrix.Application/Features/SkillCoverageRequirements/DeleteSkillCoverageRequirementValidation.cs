using FluentValidation;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Validates the structure of a <see cref="DeleteSkillCoverageRequirementCommand" />.</summary>
public sealed class DeleteSkillCoverageRequirementValidation : AbstractValidator<DeleteSkillCoverageRequirementCommand>
{
    /// <summary>Creates the structural rules for hard-deleting a coverage requirement.</summary>
    public DeleteSkillCoverageRequirementValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
