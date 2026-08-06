using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Creates an awareness topic, rejecting a code already in use.</summary>
public sealed class CreateAwarenessTopicHandler : ICommandHandler<CreateAwarenessTopicCommand, AwarenessTopicResult>
{
    private readonly IAwarenessTopicRepository awarenessTopics;
    private readonly IJobPositionRepository jobPositions;

    /// <summary>Creates the handler over the awareness topic and job position repositories.</summary>
    /// <param name="awarenessTopics">Data access for awareness topics.</param>
    /// <param name="jobPositions">Data access for job positions, used to attach the topic's required positions.</param>
    public CreateAwarenessTopicHandler(IAwarenessTopicRepository awarenessTopics, IJobPositionRepository jobPositions)
    {
        this.awarenessTopics = awarenessTopics;
        this.jobPositions = jobPositions;
    }

    /// <inheritdoc />
    public async ValueTask<AwarenessTopicResult> Handle(
        CreateAwarenessTopicCommand command,
        CancellationToken cancellationToken)
    {
        if (await awarenessTopics.CodeExistsAsync(command.Code, scopeId: null, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.awarenessTopic.code.notUnique");
        }

        var awarenessTopic = new AwarenessTopic
        {
            Code = command.Code,
            Name = command.Name,
            Description = command.Description,
            AppliesToAllEmployees = command.AppliesToAllEmployees,
        };

        if (!command.AppliesToAllEmployees)
        {
            // Existence of every id here is already confirmed by CreateAwarenessTopicValidation.
            foreach (var jobPositionId in command.JobPositionIds)
            {
                var jobPosition = await jobPositions.GetByIdAsync(jobPositionId, cancellationToken);
                awarenessTopic.JobPositions.Add(jobPosition!);
            }
        }

        awarenessTopics.Add(awarenessTopic);

        return awarenessTopic.Adapt<AwarenessTopicResult>();
    }
}
