using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>
/// Deactivates a training agent, rejecting the request when it is already inactive or when
/// active records still reference it.
/// </summary>
public sealed class DeactivateTrainingAgentHandler : ICommandHandler<DeactivateTrainingAgentCommand, TrainingAgentResult>
{
    private readonly ITrainingAgentRepository trainingAgents;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the training agent repository and the dependency guard.</summary>
    /// <param name="trainingAgents">Data access for whoever delivers training.</param>
    /// <param name="dependencyGuard">Resolves what actively references the agent.</param>
    public DeactivateTrainingAgentHandler(ITrainingAgentRepository trainingAgents, IDependencyGuard dependencyGuard)
    {
        this.trainingAgents = trainingAgents;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<TrainingAgentResult> Handle(
        DeactivateTrainingAgentCommand command,
        CancellationToken cancellationToken)
    {
        var trainingAgent = await trainingAgents.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(TrainingAgent), command.Id);

        if (!trainingAgent.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<TrainingAgent>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        trainingAgents.SetExpectedVersion(trainingAgent, command.RowVersion);
        trainingAgent.Deactivate();
        trainingAgents.Update(trainingAgent);

        return trainingAgent.Adapt<TrainingAgentResult>();
    }
}
