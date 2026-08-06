using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Replaces the writable fields of a job position requirement, rejecting a skill already required by the level.</summary>
public sealed class UpdateJobPositionRequirementHandler
    : ICommandHandler<UpdateJobPositionRequirementCommand, JobPositionRequirementResult>
{
    private readonly IJobPositionRequirementRepository requirements;

    /// <summary>Creates the handler over the job position requirement repository.</summary>
    /// <param name="requirements">Data access for the requirement profile of a job position level.</param>
    public UpdateJobPositionRequirementHandler(IJobPositionRequirementRepository requirements) =>
        this.requirements = requirements;

    /// <inheritdoc />
    public async ValueTask<JobPositionRequirementResult> Handle(
        UpdateJobPositionRequirementCommand command,
        CancellationToken cancellationToken)
    {
        var requirement = await requirements.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPositionRequirement), command.Id);

        if (await requirements.IsRequiredAsync(command.JobPositionLevelId, command.SkillId, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.jobPositionRequirement.skillId.notUnique");
        }

        requirements.SetExpectedVersion(requirement, command.RowVersion);

        requirement.JobPositionLevelId = command.JobPositionLevelId;
        requirement.SkillId = command.SkillId;
        requirement.MinimumProficiency = ProficiencyLevels.Parse(command.MinimumProficiency);
        requirement.IsMandatory = command.IsMandatory;

        requirements.Update(requirement);

        return requirement.Adapt<JobPositionRequirementResult>();
    }
}
