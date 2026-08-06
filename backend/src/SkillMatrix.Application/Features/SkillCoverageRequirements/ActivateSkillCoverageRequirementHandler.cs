using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Restores a deactivated coverage requirement, rejecting the request when its skill is inactive.</summary>
public sealed class ActivateSkillCoverageRequirementHandler
    : ICommandHandler<ActivateSkillCoverageRequirementCommand, SkillCoverageRequirementResult>
{
    private readonly ISkillCoverageRequirementRepository coverageRequirements;
    private readonly ISkillRepository skills;

    /// <summary>Creates the handler over the coverage requirement and skill repositories.</summary>
    /// <param name="coverageRequirements">Data access for minimum staffing requirements.</param>
    /// <param name="skills">Data access for skills, used to check the parent's state.</param>
    public ActivateSkillCoverageRequirementHandler(
        ISkillCoverageRequirementRepository coverageRequirements,
        ISkillRepository skills)
    {
        this.coverageRequirements = coverageRequirements;
        this.skills = skills;
    }

    /// <inheritdoc />
    public async ValueTask<SkillCoverageRequirementResult> Handle(
        ActivateSkillCoverageRequirementCommand command,
        CancellationToken cancellationToken)
    {
        var requirement = await coverageRequirements.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SkillCoverageRequirement), command.Id);

        if (requirement.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        var skill = await skills.GetByIdAsync(requirement.SkillId, cancellationToken);

        if (skill is null || !skill.IsActive)
        {
            throw new BusinessRuleViolationException("error.catalog.parentIsInactive");
        }

        coverageRequirements.SetExpectedVersion(requirement, command.RowVersion);
        requirement.Activate();
        coverageRequirements.Update(requirement);

        return requirement.Adapt<SkillCoverageRequirementResult>();
    }
}
