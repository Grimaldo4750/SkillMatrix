using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Adds a required skill to a job position level, rejecting a skill already required by it.</summary>
public sealed class CreateJobPositionRequirementHandler
    : ICommandHandler<CreateJobPositionRequirementCommand, JobPositionRequirementResult>
{
    private readonly IJobPositionRequirementRepository requirements;

    /// <summary>Creates the handler over the job position requirement repository.</summary>
    /// <param name="requirements">Data access for the requirement profile of a job position level.</param>
    public CreateJobPositionRequirementHandler(IJobPositionRequirementRepository requirements) =>
        this.requirements = requirements;

    /// <inheritdoc />
    public async ValueTask<JobPositionRequirementResult> Handle(
        CreateJobPositionRequirementCommand command,
        CancellationToken cancellationToken)
    {
        if (await requirements.IsRequiredAsync(
            command.JobPositionLevelId, command.SkillId, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.jobPositionRequirement.skillId.notUnique");
        }

        var requirement = new JobPositionRequirement
        {
            JobPositionLevelId = command.JobPositionLevelId,
            SkillId = command.SkillId,
            MinimumProficiency = ProficiencyLevels.Parse(command.MinimumProficiency),
            IsMandatory = command.IsMandatory,
        };

        requirements.Add(requirement);

        return requirement.Adapt<JobPositionRequirementResult>();
    }
}
