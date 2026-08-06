using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.Courses;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;
using SkillMatrix.Domain.Repositories.Compliance;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.Courses;

/// <summary>
/// Covers course creation: each of the three DC-3 mandatory fields (duration, thematic area,
/// specific occupation) and the validity-period rule.
/// </summary>
public sealed class CreateCourseTests
{
    private readonly ICourseRepository courses = Substitute.For<ICourseRepository>();
    private readonly IThematicAreaRepository thematicAreas = Substitute.For<IThematicAreaRepository>();
    private readonly ISpecificOccupationRepository specificOccupations = Substitute.For<ISpecificOccupationRepository>();

    private readonly Guid thematicAreaId = Guid.CreateVersion7();
    private readonly Guid specificOccupationId = Guid.CreateVersion7();

    public CreateCourseTests()
    {
        thematicAreas.GetByIdAsync(thematicAreaId, Arg.Any<CancellationToken>())
            .Returns(new ThematicArea { OfficialCode = "1", OfficialName = "Área", EnglishLabel = "Area" });
        specificOccupations.GetByIdAsync(specificOccupationId, Arg.Any<CancellationToken>())
            .Returns(new SpecificOccupation { OfficialCode = "1", OfficialName = "Ocupación", EnglishLabel = "Occupation" });
    }

    [Fact]
    public async Task Validation_rejects_a_non_positive_duration()
    {
        var validation = Validation();

        var result = await validation.ValidateAsync(ValidCommand() with { DurationHours = 0 },
            TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateCourseCommand.DurationHours)
            && failure.ErrorMessage == "validation.course.durationHours.mustBePositive");
    }

    [Fact]
    public async Task Validation_rejects_a_thematic_area_that_does_not_exist()
    {
        var validation = Validation();

        var result = await validation.ValidateAsync(ValidCommand() with { ThematicAreaId = Guid.CreateVersion7() },
            TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure => failure.PropertyName == nameof(CreateCourseCommand.ThematicAreaId));
    }

    [Fact]
    public async Task Validation_rejects_a_specific_occupation_that_does_not_exist()
    {
        var validation = Validation();

        var result = await validation.ValidateAsync(ValidCommand() with { SpecificOccupationId = Guid.CreateVersion7() },
            TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure => failure.PropertyName == nameof(CreateCourseCommand.SpecificOccupationId));
    }

    [Fact]
    public async Task Validation_rejects_a_non_positive_validity_months_when_present()
    {
        var validation = Validation();

        var result = await validation.ValidateAsync(ValidCommand() with { ValidityMonths = 0 },
            TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateCourseCommand.ValidityMonths)
            && failure.ErrorMessage == "validation.course.validityMonths.mustBePositive");
    }

    [Fact]
    public async Task Validation_accepts_a_well_formed_command()
    {
        var validation = Validation();

        var result = await validation.ValidateAsync(ValidCommand(), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Handle_rejects_a_code_already_in_use()
    {
        courses.CodeExistsAsync("C-01", null, null, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new CreateCourseHandler(courses);

        await Should.ThrowAsync<ConflictException>(
            async () => await handler.Handle(ValidCommand(), CancellationToken.None));

        courses.DidNotReceive().Add(Arg.Any<Course>());
    }

    private CreateCourseValidation Validation() => new(thematicAreas, specificOccupations);

    private CreateCourseCommand ValidCommand() => new(
        Code: "C-01",
        Name: "Arc Welding Basics",
        Description: null,
        DurationHours: 8,
        Modality: "Classroom",
        ThematicAreaId: thematicAreaId,
        SpecificOccupationId: specificOccupationId,
        IsLegallyMandatory: false,
        ValidityMonths: null);
}
