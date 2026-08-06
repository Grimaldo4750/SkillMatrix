using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Removes an awareness topic, rejecting the request when any record still references it.</summary>
public sealed class DeleteAwarenessTopicHandler : ICommandHandler<DeleteAwarenessTopicCommand, Unit>
{
    private readonly IAwarenessTopicRepository awarenessTopics;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the awareness topic repository and the dependency guard.</summary>
    /// <param name="awarenessTopics">Data access for awareness topics.</param>
    /// <param name="dependencyGuard">Resolves what actively references the topic.</param>
    public DeleteAwarenessTopicHandler(IAwarenessTopicRepository awarenessTopics, IDependencyGuard dependencyGuard)
    {
        this.awarenessTopics = awarenessTopics;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<Unit> Handle(DeleteAwarenessTopicCommand command, CancellationToken cancellationToken)
    {
        var awarenessTopic = await awarenessTopics.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(AwarenessTopic), command.Id);

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<AwarenessTopic>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        awarenessTopics.SetExpectedVersion(awarenessTopic, command.RowVersion);
        awarenessTopics.Remove(awarenessTopic);

        return Unit.Value;
    }
}
