using FluentValidation;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Validates the structure of an <see cref="ActivateJobPositionCommand" />.</summary>
public sealed class ActivateJobPositionValidation : AbstractValidator<ActivateJobPositionCommand>
{
    /// <summary>Creates the structural rules for reactivating a job position.</summary>
    public ActivateJobPositionValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
