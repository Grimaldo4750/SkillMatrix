using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>Removes a skill, rejecting the request when any record still references it.</summary>
public sealed class DeleteSkillHandler : ICommandHandler<DeleteSkillCommand, Unit>
{
    private readonly ISkillRepository skills;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the skill repository and the dependency guard.</summary>
    /// <param name="skills">Data access for skills.</param>
    /// <param name="dependencyGuard">Resolves what actively references the skill.</param>
    public DeleteSkillHandler(ISkillRepository skills, IDependencyGuard dependencyGuard)
    {
        this.skills = skills;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<Unit> Handle(DeleteSkillCommand command, CancellationToken cancellationToken)
    {
        var skill = await skills.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Skill), command.Id);

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<Skill>(command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        skills.SetExpectedVersion(skill, command.RowVersion);
        skills.Remove(skill);

        return Unit.Value;
    }
}
