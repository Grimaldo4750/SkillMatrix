using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>
/// Deactivates an awareness topic, rejecting the request when it is already inactive or when
/// active records still reference it.
/// </summary>
public sealed class DeactivateAwarenessTopicHandler : ICommandHandler<DeactivateAwarenessTopicCommand, AwarenessTopicResult>
{
    private readonly IAwarenessTopicRepository awarenessTopics;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the awareness topic repository and the dependency guard.</summary>
    /// <param name="awarenessTopics">Data access for awareness topics.</param>
    /// <param name="dependencyGuard">Resolves what actively references the topic.</param>
    public DeactivateAwarenessTopicHandler(IAwarenessTopicRepository awarenessTopics, IDependencyGuard dependencyGuard)
    {
        this.awarenessTopics = awarenessTopics;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<AwarenessTopicResult> Handle(
        DeactivateAwarenessTopicCommand command,
        CancellationToken cancellationToken)
    {
        var awarenessTopic = await awarenessTopics.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(AwarenessTopic), command.Id);

        if (!awarenessTopic.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<AwarenessTopic>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        awarenessTopics.SetExpectedVersion(awarenessTopic, command.RowVersion);
        awarenessTopic.Deactivate();
        awarenessTopics.Update(awarenessTopic);

        return awarenessTopic.Adapt<AwarenessTopicResult>();
    }
}
