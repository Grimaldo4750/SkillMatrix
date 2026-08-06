using FluentValidation;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Validates the structure of an <see cref="ActivateJobPositionRequirementCommand" />.</summary>
public sealed class ActivateJobPositionRequirementValidation : AbstractValidator<ActivateJobPositionRequirementCommand>
{
    /// <summary>Creates the structural rules for reactivating a job position requirement.</summary>
    public ActivateJobPositionRequirementValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required")
            .Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
