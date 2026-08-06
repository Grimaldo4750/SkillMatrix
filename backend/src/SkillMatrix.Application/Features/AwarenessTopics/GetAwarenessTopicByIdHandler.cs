using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Reads one awareness topic by identifier.</summary>
public sealed class GetAwarenessTopicByIdHandler : IQueryHandler<GetAwarenessTopicByIdQuery, AwarenessTopicResult>
{
    private readonly IAwarenessTopicRepository awarenessTopics;

    /// <summary>Creates the handler over the awareness topic repository.</summary>
    /// <param name="awarenessTopics">Data access for awareness topics.</param>
    public GetAwarenessTopicByIdHandler(IAwarenessTopicRepository awarenessTopics) => this.awarenessTopics = awarenessTopics;

    /// <inheritdoc />
    public async ValueTask<AwarenessTopicResult> Handle(
        GetAwarenessTopicByIdQuery query,
        CancellationToken cancellationToken)
    {
        var awarenessTopic = await awarenessTopics.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(AwarenessTopic), query.Id);

        return awarenessTopic.Adapt<AwarenessTopicResult>();
    }
}
