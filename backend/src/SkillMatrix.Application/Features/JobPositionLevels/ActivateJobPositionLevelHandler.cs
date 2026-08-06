using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Restores a deactivated job position level, rejecting the request when its job position is inactive.</summary>
public sealed class ActivateJobPositionLevelHandler : ICommandHandler<ActivateJobPositionLevelCommand, JobPositionLevelResult>
{
    private readonly IJobPositionLevelRepository levels;
    private readonly IJobPositionRepository jobPositions;

    /// <summary>Creates the handler over the job position level and job position repositories.</summary>
    /// <param name="levels">Data access for job position levels.</param>
    /// <param name="jobPositions">Data access for job positions, used to check the parent's state.</param>
    public ActivateJobPositionLevelHandler(IJobPositionLevelRepository levels, IJobPositionRepository jobPositions)
    {
        this.levels = levels;
        this.jobPositions = jobPositions;
    }

    /// <inheritdoc />
    public async ValueTask<JobPositionLevelResult> Handle(
        ActivateJobPositionLevelCommand command,
        CancellationToken cancellationToken)
    {
        var level = await levels.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPositionLevel), command.Id);

        if (level.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        var jobPosition = await jobPositions.GetByIdAsync(level.JobPositionId, cancellationToken);

        if (jobPosition is null || !jobPosition.IsActive)
        {
            throw new BusinessRuleViolationException("error.catalog.parentIsInactive");
        }

        levels.SetExpectedVersion(level, command.RowVersion);
        level.Activate();
        levels.Update(level);

        return level.Adapt<JobPositionLevelResult>();
    }
}
