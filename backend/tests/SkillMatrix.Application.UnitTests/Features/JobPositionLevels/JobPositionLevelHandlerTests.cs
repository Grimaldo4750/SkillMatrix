using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.JobPositionLevels;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.JobPositionLevels;

/// <summary>
/// Covers the two independent uniqueness rules a level must satisfy within its job position:
/// code and ordinal each unique on their own, so a clash on either one is refused.
/// </summary>
public sealed class JobPositionLevelHandlerTests
{
    private readonly IJobPositionLevelRepository levels = Substitute.For<IJobPositionLevelRepository>();
    private readonly Guid jobPositionId = Guid.CreateVersion7();

    [Fact]
    public async Task Create_rejects_a_code_already_used_within_the_same_job_position()
    {
        levels.CodeExistsAsync("A", jobPositionId, null, Arg.Any<CancellationToken>()).Returns(true);

        var handler = new CreateJobPositionLevelHandler(levels);

        await Should.ThrowAsync<ConflictException>(async () =>
            await handler.Handle(new CreateJobPositionLevelCommand(jobPositionId, "A", "Level A", 1), CancellationToken.None));

        levels.DidNotReceive().Add(Arg.Any<JobPositionLevel>());
    }

    [Fact]
    public async Task Create_rejects_an_ordinal_already_used_within_the_same_job_position()
    {
        levels.CodeExistsAsync("B", jobPositionId, null, Arg.Any<CancellationToken>()).Returns(false);
        levels.OrdinalExistsAsync(2, jobPositionId, null, Arg.Any<CancellationToken>()).Returns(true);

        var handler = new CreateJobPositionLevelHandler(levels);

        var exception = await Should.ThrowAsync<ConflictException>(async () =>
            await handler.Handle(new CreateJobPositionLevelCommand(jobPositionId, "B", "Level B", 2), CancellationToken.None));

        exception.TranslationKey.ShouldBe("validation.jobPositionLevel.ordinal.notUnique");
        levels.DidNotReceive().Add(Arg.Any<JobPositionLevel>());
    }

    [Fact]
    public async Task Create_succeeds_when_both_code_and_ordinal_are_free()
    {
        levels.CodeExistsAsync("C", jobPositionId, null, Arg.Any<CancellationToken>()).Returns(false);
        levels.OrdinalExistsAsync(3, jobPositionId, null, Arg.Any<CancellationToken>()).Returns(false);

        var handler = new CreateJobPositionLevelHandler(levels);

        var result = await handler.Handle(
            new CreateJobPositionLevelCommand(jobPositionId, "C", "Level C", 3), CancellationToken.None);

        result.Ordinal.ShouldBe(3);
        levels.Received(1).Add(Arg.Any<JobPositionLevel>());
    }
}
