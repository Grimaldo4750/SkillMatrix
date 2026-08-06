using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>
/// Deactivates a skill, rejecting the request when it is already inactive or when active
/// coverage requirements or job position requirements still reference it.
/// </summary>
public sealed class DeactivateSkillHandler : ICommandHandler<DeactivateSkillCommand, SkillResult>
{
    private readonly ISkillRepository skills;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the skill repository and the dependency guard.</summary>
    /// <param name="skills">Data access for skills.</param>
    /// <param name="dependencyGuard">Resolves what actively references the skill.</param>
    public DeactivateSkillHandler(ISkillRepository skills, IDependencyGuard dependencyGuard)
    {
        this.skills = skills;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<SkillResult> Handle(DeactivateSkillCommand command, CancellationToken cancellationToken)
    {
        var skill = await skills.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Skill), command.Id);

        if (!skill.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<Skill>(command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        skills.SetExpectedVersion(skill, command.RowVersion);
        skill.Deactivate();
        skills.Update(skill);

        return skill.Adapt<SkillResult>();
    }
}
