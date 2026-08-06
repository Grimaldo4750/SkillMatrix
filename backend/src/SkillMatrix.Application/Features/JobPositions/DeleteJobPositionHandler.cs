using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Removes a job position, rejecting the request when any record still references it.</summary>
public sealed class DeleteJobPositionHandler : ICommandHandler<DeleteJobPositionCommand, Unit>
{
    private readonly IJobPositionRepository jobPositions;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the job position repository and the dependency guard.</summary>
    /// <param name="jobPositions">Data access for job positions.</param>
    /// <param name="dependencyGuard">Resolves what actively references the job position.</param>
    public DeleteJobPositionHandler(IJobPositionRepository jobPositions, IDependencyGuard dependencyGuard)
    {
        this.jobPositions = jobPositions;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<Unit> Handle(DeleteJobPositionCommand command, CancellationToken cancellationToken)
    {
        var jobPosition = await jobPositions.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPosition), command.Id);

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<JobPosition>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        jobPositions.SetExpectedVersion(jobPosition, command.RowVersion);
        jobPositions.Remove(jobPosition);

        return Unit.Value;
    }
}
