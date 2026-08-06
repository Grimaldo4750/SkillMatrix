using FluentValidation;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Validates the structure of a <see cref="DeleteTrainingAgentCommand" />.</summary>
public sealed class DeleteTrainingAgentValidation : AbstractValidator<DeleteTrainingAgentCommand>
{
    /// <summary>Creates the structural rules for hard-deleting a training agent.</summary>
    public DeleteTrainingAgentValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
