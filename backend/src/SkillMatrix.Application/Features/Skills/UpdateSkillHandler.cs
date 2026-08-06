using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>
/// Replaces the writable fields of a skill, rejecting a code already in use and rejecting a
/// transition to critical when the skill carries no active coverage requirement — this is a
/// standing invariant, not merely a creation-time check.
/// </summary>
public sealed class UpdateSkillHandler : ICommandHandler<UpdateSkillCommand, SkillResult>
{
    private readonly ISkillRepository skills;
    private readonly ISkillCoverageRequirementRepository coverageRequirements;

    /// <summary>Creates the handler over the skill and coverage requirement repositories.</summary>
    /// <param name="skills">Data access for skills.</param>
    /// <param name="coverageRequirements">Data access for minimum staffing requirements.</param>
    public UpdateSkillHandler(ISkillRepository skills, ISkillCoverageRequirementRepository coverageRequirements)
    {
        this.skills = skills;
        this.coverageRequirements = coverageRequirements;
    }

    /// <inheritdoc />
    public async ValueTask<SkillResult> Handle(UpdateSkillCommand command, CancellationToken cancellationToken)
    {
        var skill = await skills.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Skill), command.Id);

        if (await skills.CodeExistsAsync(command.Code, scopeId: null, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.skill.code.notUnique");
        }

        if (command.IsCritical)
        {
            var activeRequirementCount = await coverageRequirements.CountAsync(
                new CatalogQuery(0, 1, null, true, command.Id, CatalogSortField.Name, false), cancellationToken);

            if (activeRequirementCount == 0)
            {
                throw new BusinessRuleViolationException("error.skill.criticalRequiresCoverageRequirement");
            }
        }

        skills.SetExpectedVersion(skill, command.RowVersion);

        skill.SkillCategoryId = command.SkillCategoryId;
        skill.Code = command.Code;
        skill.Name = command.Name;
        skill.Description = command.Description;
        skill.IsCritical = command.IsCritical;
        skill.Expires = command.Expires;
        skill.ValidityMonths = command.ValidityMonths;
        skill.RequiresCertification = command.RequiresCertification;

        skills.Update(skill);

        return skill.Adapt<SkillResult>();
    }
}
