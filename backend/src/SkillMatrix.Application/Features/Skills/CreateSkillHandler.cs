using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>
/// Creates a skill, rejecting a code already in use, and stages the coverage requirements
/// submitted alongside a critical skill in the same operation.
/// </summary>
public sealed class CreateSkillHandler : ICommandHandler<CreateSkillCommand, SkillResult>
{
    private readonly ISkillRepository skills;
    private readonly ISkillCoverageRequirementRepository coverageRequirements;

    /// <summary>Creates the handler over the skill and coverage requirement repositories.</summary>
    /// <param name="skills">Data access for skills.</param>
    /// <param name="coverageRequirements">Data access for minimum staffing requirements.</param>
    public CreateSkillHandler(ISkillRepository skills, ISkillCoverageRequirementRepository coverageRequirements)
    {
        this.skills = skills;
        this.coverageRequirements = coverageRequirements;
    }

    /// <inheritdoc />
    public async ValueTask<SkillResult> Handle(CreateSkillCommand command, CancellationToken cancellationToken)
    {
        if (await skills.CodeExistsAsync(command.Code, scopeId: null, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.skill.code.notUnique");
        }

        var skill = new Skill
        {
            SkillCategoryId = command.SkillCategoryId,
            Code = command.Code,
            Name = command.Name,
            Description = command.Description,
            IsCritical = command.IsCritical,
            Expires = command.Expires,
            ValidityMonths = command.ValidityMonths,
            RequiresCertification = command.RequiresCertification,
        };

        skills.Add(skill);

        foreach (var requirement in command.CoverageRequirements)
        {
            coverageRequirements.Add(new SkillCoverageRequirement
            {
                SkillId = skill.Id,
                ProductionLineId = requirement.ProductionLineId,
                ShiftId = requirement.ShiftId,
                MinimumProficiency = ProficiencyLevels.Parse(requirement.MinimumProficiency),
                MinimumQualifiedHeadcount = requirement.MinimumQualifiedHeadcount,
            });
        }

        return skill.Adapt<SkillResult>();
    }
}
