using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>
/// Deactivates a coverage requirement, rejecting the request when it is already inactive or when
/// it is the last active requirement of a critical skill — at least one must remain at all times.
/// </summary>
public sealed class DeactivateSkillCoverageRequirementHandler
    : ICommandHandler<DeactivateSkillCoverageRequirementCommand, SkillCoverageRequirementResult>
{
    private readonly ISkillCoverageRequirementRepository coverageRequirements;
    private readonly ISkillRepository skills;

    /// <summary>Creates the handler over the coverage requirement and skill repositories.</summary>
    /// <param name="coverageRequirements">Data access for minimum staffing requirements.</param>
    /// <param name="skills">Data access for skills, used to check whether the skill is critical.</param>
    public DeactivateSkillCoverageRequirementHandler(
        ISkillCoverageRequirementRepository coverageRequirements,
        ISkillRepository skills)
    {
        this.coverageRequirements = coverageRequirements;
        this.skills = skills;
    }

    /// <inheritdoc />
    public async ValueTask<SkillCoverageRequirementResult> Handle(
        DeactivateSkillCoverageRequirementCommand command,
        CancellationToken cancellationToken)
    {
        var requirement = await coverageRequirements.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SkillCoverageRequirement), command.Id);

        if (!requirement.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var skill = await skills.GetByIdAsync(requirement.SkillId, cancellationToken);

        if (skill is { IsCritical: true })
        {
            var activeCount = await coverageRequirements.CountAsync(
                new CatalogQuery(0, 1, null, true, requirement.SkillId, CatalogSortField.Name, false),
                cancellationToken);

            if (activeCount <= 1)
            {
                throw new BusinessRuleViolationException("error.skillCoverageRequirement.lastRequirementOnCriticalSkill");
            }
        }

        coverageRequirements.SetExpectedVersion(requirement, command.RowVersion);
        requirement.Deactivate();
        coverageRequirements.Update(requirement);

        return requirement.Adapt<SkillCoverageRequirementResult>();
    }
}
