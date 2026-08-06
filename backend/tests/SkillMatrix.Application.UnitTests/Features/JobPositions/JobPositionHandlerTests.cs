using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.JobPositions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.JobPositions;

/// <summary>Covers job position creation and validators: code uniqueness scoped to the department.</summary>
public sealed class JobPositionHandlerTests
{
    private readonly IJobPositionRepository jobPositions = Substitute.For<IJobPositionRepository>();
    private readonly IDepartmentRepository departments = Substitute.For<IDepartmentRepository>();
    private readonly Guid departmentId = Guid.CreateVersion7();

    [Fact]
    public async Task Create_rejects_a_code_already_used_within_the_same_department()
    {
        jobPositions.CodeExistsAsync("JP-01", departmentId, null, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new CreateJobPositionHandler(jobPositions);

        await Should.ThrowAsync<ConflictException>(async () =>
            await handler.Handle(
                new CreateJobPositionCommand(departmentId, "JP-01", "Assembly Operator", null),
                CancellationToken.None));

        jobPositions.DidNotReceive().Add(Arg.Any<JobPosition>());
    }

    [Fact]
    public async Task CreateValidation_rejects_a_department_that_does_not_exist()
    {
        departments.ExistsAsync(departmentId, Arg.Any<CancellationToken>()).Returns(false);
        var validation = new CreateJobPositionValidation(departments);

        var result = await validation.ValidateAsync(
            new CreateJobPositionCommand(departmentId, "JP-01", "Assembly Operator", null),
            TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateJobPositionCommand.DepartmentId)
            && failure.ErrorMessage == "validation.jobPosition.departmentId.notFound");
    }
}
