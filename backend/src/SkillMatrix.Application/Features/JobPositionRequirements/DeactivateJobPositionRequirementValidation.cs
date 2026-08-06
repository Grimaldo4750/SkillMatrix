using FluentValidation;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Validates the structure of a <see cref="DeactivateJobPositionRequirementCommand" />.</summary>
public sealed class DeactivateJobPositionRequirementValidation : AbstractValidator<DeactivateJobPositionRequirementCommand>
{
    /// <summary>Creates the structural rules for deactivating a job position requirement.</summary>
    public DeactivateJobPositionRequirementValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required")
            .Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
