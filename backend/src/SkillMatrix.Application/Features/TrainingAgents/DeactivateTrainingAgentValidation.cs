using FluentValidation;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Validates the structure of a <see cref="DeactivateTrainingAgentCommand" />.</summary>
public sealed class DeactivateTrainingAgentValidation : AbstractValidator<DeactivateTrainingAgentCommand>
{
    /// <summary>Creates the structural rules for deactivating a training agent.</summary>
    public DeactivateTrainingAgentValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
