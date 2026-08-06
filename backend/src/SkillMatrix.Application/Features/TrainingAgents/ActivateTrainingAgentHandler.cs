using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Restores a deactivated training agent. A training agent has no parent, so there is no parent-inactive rule to check.</summary>
public sealed class ActivateTrainingAgentHandler : ICommandHandler<ActivateTrainingAgentCommand, TrainingAgentResult>
{
    private readonly ITrainingAgentRepository trainingAgents;

    /// <summary>Creates the handler over the training agent repository.</summary>
    /// <param name="trainingAgents">Data access for whoever delivers training.</param>
    public ActivateTrainingAgentHandler(ITrainingAgentRepository trainingAgents) => this.trainingAgents = trainingAgents;

    /// <inheritdoc />
    public async ValueTask<TrainingAgentResult> Handle(
        ActivateTrainingAgentCommand command,
        CancellationToken cancellationToken)
    {
        var trainingAgent = await trainingAgents.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(TrainingAgent), command.Id);

        if (trainingAgent.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        trainingAgents.SetExpectedVersion(trainingAgent, command.RowVersion);
        trainingAgent.Activate();
        trainingAgents.Update(trainingAgent);

        return trainingAgent.Adapt<TrainingAgentResult>();
    }
}
