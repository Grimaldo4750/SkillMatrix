using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>
/// Deactivates a job position level, rejecting the request when it is already inactive or when
/// active records — assignments or requirement profiles — still reference it.
/// </summary>
public sealed class DeactivateJobPositionLevelHandler
    : ICommandHandler<DeactivateJobPositionLevelCommand, JobPositionLevelResult>
{
    private readonly IJobPositionLevelRepository levels;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the job position level repository and the dependency guard.</summary>
    /// <param name="levels">Data access for job position levels.</param>
    /// <param name="dependencyGuard">Resolves what actively references the level.</param>
    public DeactivateJobPositionLevelHandler(IJobPositionLevelRepository levels, IDependencyGuard dependencyGuard)
    {
        this.levels = levels;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<JobPositionLevelResult> Handle(
        DeactivateJobPositionLevelCommand command,
        CancellationToken cancellationToken)
    {
        var level = await levels.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPositionLevel), command.Id);

        if (!level.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<JobPositionLevel>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        levels.SetExpectedVersion(level, command.RowVersion);
        level.Deactivate();
        levels.Update(level);

        return level.Adapt<JobPositionLevelResult>();
    }
}
