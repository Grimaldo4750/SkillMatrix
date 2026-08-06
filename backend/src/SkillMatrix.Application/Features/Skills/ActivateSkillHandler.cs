using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>Restores a deactivated skill, rejecting the request when its category is inactive.</summary>
public sealed class ActivateSkillHandler : ICommandHandler<ActivateSkillCommand, SkillResult>
{
    private readonly ISkillRepository skills;
    private readonly ISkillCategoryRepository skillCategories;

    /// <summary>Creates the handler over the skill and skill category repositories.</summary>
    /// <param name="skills">Data access for skills.</param>
    /// <param name="skillCategories">Data access for skill categories, used to check the parent's state.</param>
    public ActivateSkillHandler(ISkillRepository skills, ISkillCategoryRepository skillCategories)
    {
        this.skills = skills;
        this.skillCategories = skillCategories;
    }

    /// <inheritdoc />
    public async ValueTask<SkillResult> Handle(ActivateSkillCommand command, CancellationToken cancellationToken)
    {
        var skill = await skills.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Skill), command.Id);

        if (skill.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        var category = await skillCategories.GetByIdAsync(skill.SkillCategoryId, cancellationToken);

        if (category is null || !category.IsActive)
        {
            throw new BusinessRuleViolationException("error.catalog.parentIsInactive");
        }

        skills.SetExpectedVersion(skill, command.RowVersion);
        skill.Activate();
        skills.Update(skill);

        return skill.Adapt<SkillResult>();
    }
}
