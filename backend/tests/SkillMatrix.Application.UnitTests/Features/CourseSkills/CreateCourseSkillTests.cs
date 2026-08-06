using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.CourseSkills;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.CourseSkills;

/// <summary>Covers course-skill linking: duplicate linkage rejection and the granted proficiency.</summary>
public sealed class CreateCourseSkillTests
{
    private readonly ICourseSkillRepository courseSkills = Substitute.For<ICourseSkillRepository>();
    private readonly ICourseRepository courses = Substitute.For<ICourseRepository>();
    private readonly ISkillRepository skills = Substitute.For<ISkillRepository>();

    private readonly Guid courseId = Guid.CreateVersion7();
    private readonly Guid skillId = Guid.CreateVersion7();

    public CreateCourseSkillTests()
    {
        courses.ExistsAsync(courseId, Arg.Any<CancellationToken>()).Returns(true);
        skills.ExistsAsync(skillId, Arg.Any<CancellationToken>()).Returns(true);
    }

    [Fact]
    public async Task Validation_rejects_an_unknown_proficiency_name()
    {
        var validation = new CreateCourseSkillValidation(courses, skills);

        var result = await validation.ValidateAsync(
            new CreateCourseSkillCommand(courseId, skillId, "Expert"), TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateCourseSkillCommand.GrantedProficiency)
            && failure.ErrorMessage == "validation.courseSkill.grantedProficiency.unknown");
    }

    [Fact]
    public async Task Handle_rejects_a_skill_already_linked_to_the_course()
    {
        courseSkills.IsLinkedAsync(courseId, skillId, null, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new CreateCourseSkillHandler(courseSkills);

        await Should.ThrowAsync<ConflictException>(async () => await handler.Handle(
            new CreateCourseSkillCommand(courseId, skillId, "Unassisted"), CancellationToken.None));

        courseSkills.DidNotReceive().Add(Arg.Any<CourseSkill>());
    }

    [Fact]
    public async Task Handle_stages_the_link_with_the_granted_proficiency()
    {
        courseSkills.IsLinkedAsync(courseId, skillId, null, Arg.Any<CancellationToken>()).Returns(false);
        var handler = new CreateCourseSkillHandler(courseSkills);

        var result = await handler.Handle(
            new CreateCourseSkillCommand(courseId, skillId, "Owner"), CancellationToken.None);

        result.GrantedProficiency.ShouldBe("Owner");
        courseSkills.Received(1).Add(Arg.Any<CourseSkill>());
    }
}
