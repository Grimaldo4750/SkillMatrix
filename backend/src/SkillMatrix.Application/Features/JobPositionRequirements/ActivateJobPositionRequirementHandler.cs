using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>
/// Restores a deactivated job position requirement, rejecting the request when its level or
/// skill is inactive.
/// </summary>
public sealed class ActivateJobPositionRequirementHandler
    : ICommandHandler<ActivateJobPositionRequirementCommand, JobPositionRequirementResult>
{
    private readonly IJobPositionRequirementRepository requirements;
    private readonly IJobPositionLevelRepository jobPositionLevels;
    private readonly ISkillRepository skills;

    /// <summary>Creates the handler over the requirement, job position level, and skill repositories.</summary>
    /// <param name="requirements">Data access for the requirement profile of a job position level.</param>
    /// <param name="jobPositionLevels">Data access for job position levels, used to check the level's state.</param>
    /// <param name="skills">Data access for skills, used to check the skill's state.</param>
    public ActivateJobPositionRequirementHandler(
        IJobPositionRequirementRepository requirements,
        IJobPositionLevelRepository jobPositionLevels,
        ISkillRepository skills)
    {
        this.requirements = requirements;
        this.jobPositionLevels = jobPositionLevels;
        this.skills = skills;
    }

    /// <inheritdoc />
    public async ValueTask<JobPositionRequirementResult> Handle(
        ActivateJobPositionRequirementCommand command,
        CancellationToken cancellationToken)
    {
        var requirement = await requirements.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPositionRequirement), command.Id);

        if (requirement.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        var jobPositionLevel = await jobPositionLevels.GetByIdAsync(requirement.JobPositionLevelId, cancellationToken);
        var skill = await skills.GetByIdAsync(requirement.SkillId, cancellationToken);

        if (jobPositionLevel is null || !jobPositionLevel.IsActive || skill is null || !skill.IsActive)
        {
            throw new BusinessRuleViolationException("error.catalog.parentIsInactive");
        }

        requirements.SetExpectedVersion(requirement, command.RowVersion);
        requirement.Activate();
        requirements.Update(requirement);

        return requirement.Adapt<JobPositionRequirementResult>();
    }
}
