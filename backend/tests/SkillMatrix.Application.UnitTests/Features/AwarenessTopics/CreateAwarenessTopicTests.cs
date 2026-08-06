using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Features.AwarenessTopics;
using SkillMatrix.Domain.Repositories.Organization;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.AwarenessTopics;

/// <summary>
/// Covers the job-position requirement of an awareness topic: at least one job position is
/// required when the topic does not apply to all employees, and every referenced position must
/// exist.
/// </summary>
public sealed class CreateAwarenessTopicTests
{
    private readonly IJobPositionRepository jobPositions = Substitute.For<IJobPositionRepository>();
    private readonly Guid jobPositionId = Guid.CreateVersion7();

    public CreateAwarenessTopicTests() =>
        jobPositions.ExistsAsync(jobPositionId, Arg.Any<CancellationToken>()).Returns(true);

    [Fact]
    public async Task Validation_rejects_no_job_positions_when_not_applying_to_all()
    {
        var validation = new CreateAwarenessTopicValidation(jobPositions);
        var command = new CreateAwarenessTopicCommand("AT-01", "Fire Safety", null, false, []);

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateAwarenessTopicCommand.JobPositionIds)
            && failure.ErrorMessage == "validation.awarenessTopic.jobPositionIds.requiredWhenNotAppliesToAll");
    }

    [Fact]
    public async Task Validation_accepts_no_job_positions_when_applying_to_all()
    {
        var validation = new CreateAwarenessTopicValidation(jobPositions);
        var command = new CreateAwarenessTopicCommand("AT-01", "Fire Safety", null, true, []);

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validation_rejects_a_job_position_that_does_not_exist()
    {
        var validation = new CreateAwarenessTopicValidation(jobPositions);
        var command = new CreateAwarenessTopicCommand("AT-01", "Fire Safety", null, false, [Guid.CreateVersion7()]);

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.ErrorMessage == "validation.awarenessTopic.jobPositionIds.notFound");
    }

    [Fact]
    public async Task Validation_accepts_an_existing_job_position()
    {
        var validation = new CreateAwarenessTopicValidation(jobPositions);
        var command = new CreateAwarenessTopicCommand("AT-01", "Fire Safety", null, false, [jobPositionId]);

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }
}
