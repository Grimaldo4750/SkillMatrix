using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>
/// Replaces the writable fields of an awareness topic, rejecting a code already in use, and
/// replaces its required job positions wholesale with the submitted set.
/// </summary>
public sealed class UpdateAwarenessTopicHandler : ICommandHandler<UpdateAwarenessTopicCommand, AwarenessTopicResult>
{
    private readonly IAwarenessTopicRepository awarenessTopics;
    private readonly IJobPositionRepository jobPositions;

    /// <summary>Creates the handler over the awareness topic and job position repositories.</summary>
    /// <param name="awarenessTopics">Data access for awareness topics.</param>
    /// <param name="jobPositions">Data access for job positions, used to attach the topic's required positions.</param>
    public UpdateAwarenessTopicHandler(IAwarenessTopicRepository awarenessTopics, IJobPositionRepository jobPositions)
    {
        this.awarenessTopics = awarenessTopics;
        this.jobPositions = jobPositions;
    }

    /// <inheritdoc />
    public async ValueTask<AwarenessTopicResult> Handle(
        UpdateAwarenessTopicCommand command,
        CancellationToken cancellationToken)
    {
        var awarenessTopic = await awarenessTopics.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(AwarenessTopic), command.Id);

        if (await awarenessTopics.CodeExistsAsync(command.Code, scopeId: null, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.awarenessTopic.code.notUnique");
        }

        awarenessTopics.SetExpectedVersion(awarenessTopic, command.RowVersion);

        awarenessTopic.Code = command.Code;
        awarenessTopic.Name = command.Name;
        awarenessTopic.Description = command.Description;
        awarenessTopic.AppliesToAllEmployees = command.AppliesToAllEmployees;

        awarenessTopic.JobPositions.Clear();

        if (!command.AppliesToAllEmployees)
        {
            // Existence of every id here is already confirmed by UpdateAwarenessTopicValidation.
            foreach (var jobPositionId in command.JobPositionIds)
            {
                var jobPosition = await jobPositions.GetByIdAsync(jobPositionId, cancellationToken);
                awarenessTopic.JobPositions.Add(jobPosition!);
            }
        }

        awarenessTopics.Update(awarenessTopic);

        return awarenessTopic.Adapt<AwarenessTopicResult>();
    }
}
