using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>
/// Deactivates a job position, rejecting the request when it is already inactive or when active
/// levels still reference it.
/// </summary>
public sealed class DeactivateJobPositionHandler : ICommandHandler<DeactivateJobPositionCommand, JobPositionResult>
{
    private readonly IJobPositionRepository jobPositions;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the job position repository and the dependency guard.</summary>
    /// <param name="jobPositions">Data access for job positions.</param>
    /// <param name="dependencyGuard">Resolves what actively references the job position.</param>
    public DeactivateJobPositionHandler(IJobPositionRepository jobPositions, IDependencyGuard dependencyGuard)
    {
        this.jobPositions = jobPositions;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<JobPositionResult> Handle(
        DeactivateJobPositionCommand command,
        CancellationToken cancellationToken)
    {
        var jobPosition = await jobPositions.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPosition), command.Id);

        if (!jobPosition.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<JobPosition>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        jobPositions.SetExpectedVersion(jobPosition, command.RowVersion);
        jobPosition.Deactivate();
        jobPositions.Update(jobPosition);

        return jobPosition.Adapt<JobPositionResult>();
    }
}
