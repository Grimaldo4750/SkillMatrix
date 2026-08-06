using FluentValidation;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Validates the structure of a <see cref="DeactivateJobPositionCommand" />.</summary>
public sealed class DeactivateJobPositionValidation : AbstractValidator<DeactivateJobPositionCommand>
{
    /// <summary>Creates the structural rules for deactivating a job position.</summary>
    public DeactivateJobPositionValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
