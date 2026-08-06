using FluentValidation;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Validates the structure of an <see cref="ActivateJobPositionLevelCommand" />.</summary>
public sealed class ActivateJobPositionLevelValidation : AbstractValidator<ActivateJobPositionLevelCommand>
{
    /// <summary>Creates the structural rules for reactivating a job position level.</summary>
    public ActivateJobPositionLevelValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
