using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Removes a job position level, rejecting the request when any record still references it.</summary>
public sealed class DeleteJobPositionLevelHandler : ICommandHandler<DeleteJobPositionLevelCommand, Unit>
{
    private readonly IJobPositionLevelRepository levels;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the job position level repository and the dependency guard.</summary>
    /// <param name="levels">Data access for job position levels.</param>
    /// <param name="dependencyGuard">Resolves what actively references the level.</param>
    public DeleteJobPositionLevelHandler(IJobPositionLevelRepository levels, IDependencyGuard dependencyGuard)
    {
        this.levels = levels;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<Unit> Handle(DeleteJobPositionLevelCommand command, CancellationToken cancellationToken)
    {
        var level = await levels.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobPositionLevel), command.Id);

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<JobPositionLevel>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        levels.SetExpectedVersion(level, command.RowVersion);
        levels.Remove(level);

        return Unit.Value;
    }
}
