using FluentValidation;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Validates the structure of a <see cref="DeactivateJobPositionLevelCommand" />.</summary>
public sealed class DeactivateJobPositionLevelValidation : AbstractValidator<DeactivateJobPositionLevelCommand>
{
    /// <summary>Creates the structural rules for deactivating a job position level.</summary>
    public DeactivateJobPositionLevelValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
