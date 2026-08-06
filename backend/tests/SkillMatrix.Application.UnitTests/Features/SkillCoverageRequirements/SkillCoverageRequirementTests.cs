using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.SkillCoverageRequirements;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Enums;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.SkillCoverageRequirements;

/// <summary>
/// Covers coverage requirement creation (uniqueness on line and shift within the skill) and the
/// FR-032 rule that a critical skill's last active requirement cannot be deactivated.
/// </summary>
public sealed class SkillCoverageRequirementTests
{
    private readonly ISkillCoverageRequirementRepository coverageRequirements =
        Substitute.For<ISkillCoverageRequirementRepository>();
    private readonly ISkillRepository skills = Substitute.For<ISkillRepository>();

    private readonly Guid skillId = Guid.CreateVersion7();
    private readonly Guid productionLineId = Guid.CreateVersion7();
    private readonly Guid shiftId = Guid.CreateVersion7();

    [Fact]
    public async Task Create_rejects_a_line_and_shift_pair_already_recorded_for_the_skill()
    {
        coverageRequirements.ExistsForAsync(skillId, productionLineId, shiftId, null, Arg.Any<CancellationToken>())
            .Returns(true);

        var handler = new CreateSkillCoverageRequirementHandler(coverageRequirements);
        var command = new CreateSkillCoverageRequirementCommand(skillId, productionLineId, shiftId, "Unassisted", 2);

        await Should.ThrowAsync<ConflictException>(
            async () => await handler.Handle(command, CancellationToken.None));

        coverageRequirements.DidNotReceive().Add(Arg.Any<SkillCoverageRequirement>());
    }

    [Fact]
    public async Task Deactivate_rejects_the_last_active_requirement_of_a_critical_skill()
    {
        var requirement = new SkillCoverageRequirement
        {
            SkillId = skillId,
            ProductionLineId = productionLineId,
            ShiftId = shiftId,
            MinimumProficiency = ProficiencyLevel.Unassisted,
            MinimumQualifiedHeadcount = 2,
        };
        var skill = new Skill
        {
            SkillCategoryId = Guid.CreateVersion7(), Code = "SK-01", Name = "Welding", IsCritical = true,
        };

        coverageRequirements.GetByIdAsync(requirement.Id, Arg.Any<CancellationToken>()).Returns(requirement);
        skills.GetByIdAsync(skillId, Arg.Any<CancellationToken>()).Returns(skill);
        coverageRequirements.CountAsync(Arg.Any<CatalogQuery>(), Arg.Any<CancellationToken>())
            .Returns(1);

        var handler = new DeactivateSkillCoverageRequirementHandler(coverageRequirements, skills);
        var command = new DeactivateSkillCoverageRequirementCommand(requirement.Id, "No longer needed.", requirement.RowVersion);

        var exception = await Should.ThrowAsync<BusinessRuleViolationException>(
            async () => await handler.Handle(command, CancellationToken.None));

        exception.TranslationKey.ShouldBe("error.skillCoverageRequirement.lastRequirementOnCriticalSkill");
    }

    [Fact]
    public async Task Deactivate_succeeds_when_another_active_requirement_remains()
    {
        var requirement = new SkillCoverageRequirement
        {
            SkillId = skillId,
            ProductionLineId = productionLineId,
            ShiftId = shiftId,
            MinimumProficiency = ProficiencyLevel.Unassisted,
            MinimumQualifiedHeadcount = 2,
        };
        var skill = new Skill
        {
            SkillCategoryId = Guid.CreateVersion7(), Code = "SK-01", Name = "Welding", IsCritical = true,
        };

        coverageRequirements.GetByIdAsync(requirement.Id, Arg.Any<CancellationToken>()).Returns(requirement);
        skills.GetByIdAsync(skillId, Arg.Any<CancellationToken>()).Returns(skill);
        coverageRequirements.CountAsync(Arg.Any<CatalogQuery>(), Arg.Any<CancellationToken>())
            .Returns(2);

        var handler = new DeactivateSkillCoverageRequirementHandler(coverageRequirements, skills);
        var command = new DeactivateSkillCoverageRequirementCommand(requirement.Id, "No longer needed.", requirement.RowVersion);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsActive.ShouldBeFalse();
    }
}
