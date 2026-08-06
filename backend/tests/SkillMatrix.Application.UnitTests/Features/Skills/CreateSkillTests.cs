using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.Skills;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;
using SkillMatrix.Domain.Repositories.Organization;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.Skills;

/// <summary>
/// Covers skill creation: the critical-skill coverage rule of FR-032, the validity-period rule
/// of FR-031, and code uniqueness.
/// </summary>
public sealed class CreateSkillTests
{
    private readonly ISkillRepository skills = Substitute.For<ISkillRepository>();
    private readonly ISkillCategoryRepository skillCategories = Substitute.For<ISkillCategoryRepository>();
    private readonly ISkillCoverageRequirementRepository coverageRequirements =
        Substitute.For<ISkillCoverageRequirementRepository>();
    private readonly IProductionLineRepository productionLines = Substitute.For<IProductionLineRepository>();
    private readonly IShiftRepository shifts = Substitute.For<IShiftRepository>();

    private readonly Guid skillCategoryId = Guid.CreateVersion7();
    private readonly Guid productionLineId = Guid.CreateVersion7();
    private readonly Guid shiftId = Guid.CreateVersion7();

    public CreateSkillTests()
    {
        skillCategories.ExistsAsync(skillCategoryId, Arg.Any<CancellationToken>()).Returns(true);
        productionLines.ExistsAsync(productionLineId, Arg.Any<CancellationToken>()).Returns(true);
        shifts.ExistsAsync(shiftId, Arg.Any<CancellationToken>()).Returns(true);
    }

    [Fact]
    public async Task Validation_rejects_a_critical_skill_with_no_coverage_requirement()
    {
        var validation = Validation();
        var command = ValidCommand(isCritical: true) with { CoverageRequirements = [] };

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateSkillCommand.CoverageRequirements)
            && failure.ErrorMessage == "validation.skill.coverageRequirements.requiredWhenCritical");
    }

    [Fact]
    public async Task Validation_accepts_a_critical_skill_with_one_coverage_requirement()
    {
        var validation = Validation();
        var command = ValidCommand(isCritical: true) with
        {
            CoverageRequirements = [new CreateSkillCoverageRequirementInput(productionLineId, shiftId, "Unassisted", 2)],
        };

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validation_rejects_expires_true_with_no_validity_months()
    {
        var validation = Validation();
        var command = ValidCommand(isCritical: false) with { Expires = true, ValidityMonths = null };

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateSkillCommand.ValidityMonths)
            && failure.ErrorMessage == "validation.skill.validityMonths.requiredWhenExpires");
    }

    [Fact]
    public async Task Validation_rejects_expires_false_with_validity_months_present()
    {
        var validation = Validation();
        var command = ValidCommand(isCritical: false) with { Expires = false, ValidityMonths = 12 };

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateSkillCommand.ValidityMonths)
            && failure.ErrorMessage == "validation.skill.validityMonths.mustBeNullWhenNotExpiring");
    }

    [Fact]
    public async Task Handle_rejects_a_code_already_in_use()
    {
        skills.CodeExistsAsync("SK-01", null, null, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new CreateSkillHandler(skills, coverageRequirements);

        await Should.ThrowAsync<ConflictException>(
            async () => await handler.Handle(ValidCommand(isCritical: false), CancellationToken.None));

        skills.DidNotReceive().Add(Arg.Any<Skill>());
    }

    [Fact]
    public async Task Handle_stages_the_skill_and_its_inline_coverage_requirement()
    {
        skills.CodeExistsAsync("SK-01", null, null, Arg.Any<CancellationToken>()).Returns(false);
        var handler = new CreateSkillHandler(skills, coverageRequirements);
        var command = ValidCommand(isCritical: true) with
        {
            CoverageRequirements = [new CreateSkillCoverageRequirementInput(productionLineId, shiftId, "Unassisted", 2)],
        };

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsCritical.ShouldBeTrue();
        skills.Received(1).Add(Arg.Any<Skill>());
        coverageRequirements.Received(1).Add(Arg.Is<SkillCoverageRequirement>(requirement =>
            requirement != null
            && requirement.ProductionLineId == productionLineId
            && requirement.ShiftId == shiftId
            && requirement.MinimumQualifiedHeadcount == 2));
    }

    private CreateSkillValidation Validation() => new(skillCategories, productionLines, shifts);

    private CreateSkillCommand ValidCommand(bool isCritical) => new(
        SkillCategoryId: skillCategoryId,
        Code: "SK-01",
        Name: "MIG Welding",
        Description: null,
        IsCritical: isCritical,
        Expires: false,
        ValidityMonths: null,
        RequiresCertification: false,
        CoverageRequirements: []);
}
