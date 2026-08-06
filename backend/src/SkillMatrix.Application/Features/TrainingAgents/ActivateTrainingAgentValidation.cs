using FluentValidation;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Validates the structure of an <see cref="ActivateTrainingAgentCommand" />.</summary>
public sealed class ActivateTrainingAgentValidation : AbstractValidator<ActivateTrainingAgentCommand>
{
    /// <summary>Creates the structural rules for reactivating a training agent.</summary>
    public ActivateTrainingAgentValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
