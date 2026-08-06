using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.JobPositionRequirements;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;
using SkillMatrix.Domain.Repositories.Organization;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.JobPositionRequirements;

/// <summary>
/// Covers job position requirement creation: duplicate skill rejection within the same level,
/// and rejection of a reference to an inactive skill.
/// </summary>
public sealed class JobPositionRequirementTests
{
    private readonly IJobPositionRequirementRepository requirements = Substitute.For<IJobPositionRequirementRepository>();
    private readonly IJobPositionLevelRepository jobPositionLevels = Substitute.For<IJobPositionLevelRepository>();
    private readonly ISkillRepository skills = Substitute.For<ISkillRepository>();

    private readonly Guid levelId = Guid.CreateVersion7();
    private readonly Guid skillId = Guid.CreateVersion7();

    public JobPositionRequirementTests() =>
        jobPositionLevels.ExistsAsync(levelId, Arg.Any<CancellationToken>()).Returns(true);

    [Fact]
    public async Task Validation_rejects_a_reference_to_an_inactive_skill()
    {
        var inactiveSkill = new Skill
        {
            SkillCategoryId = Guid.CreateVersion7(), Code = "SK-01", Name = "Welding",
        };
        inactiveSkill.Deactivate();
        skills.GetByIdAsync(skillId, Arg.Any<CancellationToken>()).Returns(inactiveSkill);

        var validation = new CreateJobPositionRequirementValidation(jobPositionLevels, skills);
        var command = new CreateJobPositionRequirementCommand(levelId, skillId, "Unassisted", true);

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.ErrorMessage == "validation.jobPositionRequirement.skillId.notFoundOrInactive");
    }

    [Fact]
    public async Task Handle_rejects_a_skill_already_required_by_the_level()
    {
        requirements.IsRequiredAsync(levelId, skillId, null, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new CreateJobPositionRequirementHandler(requirements);

        await Should.ThrowAsync<ConflictException>(async () => await handler.Handle(
            new CreateJobPositionRequirementCommand(levelId, skillId, "Unassisted", true), CancellationToken.None));

        requirements.DidNotReceive().Add(Arg.Any<JobPositionRequirement>());
    }

    [Fact]
    public async Task Handle_stages_a_new_requirement_when_the_skill_is_not_already_required()
    {
        requirements.IsRequiredAsync(levelId, skillId, null, Arg.Any<CancellationToken>()).Returns(false);
        var handler = new CreateJobPositionRequirementHandler(requirements);

        var result = await handler.Handle(
            new CreateJobPositionRequirementCommand(levelId, skillId, "Owner", false), CancellationToken.None);

        result.MinimumProficiency.ShouldBe("Owner");
        result.IsMandatory.ShouldBeFalse();
        requirements.Received(1).Add(Arg.Any<JobPositionRequirement>());
    }
}
