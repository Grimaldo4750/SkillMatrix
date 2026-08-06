using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Restores a deactivated awareness topic. A topic has no parent, so there is no parent-inactive rule to check.</summary>
public sealed class ActivateAwarenessTopicHandler : ICommandHandler<ActivateAwarenessTopicCommand, AwarenessTopicResult>
{
    private readonly IAwarenessTopicRepository awarenessTopics;

    /// <summary>Creates the handler over the awareness topic repository.</summary>
    /// <param name="awarenessTopics">Data access for awareness topics.</param>
    public ActivateAwarenessTopicHandler(IAwarenessTopicRepository awarenessTopics) => this.awarenessTopics = awarenessTopics;

    /// <inheritdoc />
    public async ValueTask<AwarenessTopicResult> Handle(
        ActivateAwarenessTopicCommand command,
        CancellationToken cancellationToken)
    {
        var awarenessTopic = await awarenessTopics.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(AwarenessTopic), command.Id);

        if (awarenessTopic.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        awarenessTopics.SetExpectedVersion(awarenessTopic, command.RowVersion);
        awarenessTopic.Activate();
        awarenessTopics.Update(awarenessTopic);

        return awarenessTopic.Adapt<AwarenessTopicResult>();
    }
}
