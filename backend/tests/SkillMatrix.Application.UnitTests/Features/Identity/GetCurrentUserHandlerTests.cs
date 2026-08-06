using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Features.Identity;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.Identity;

/// <summary>Covers the handler that projects the current-user abstraction into the query result.</summary>
public sealed class GetCurrentUserHandlerTests
{
    [Fact]
    public async Task Handle_projects_the_current_user_and_marks_the_result_simulated()
    {
        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.UserId.Returns("sim-training-admin-001");
        currentUser.DisplayName.Returns("Simulated Training Administrator");
        currentUser.Department.Returns("Human Resources");
        currentUser.Scopes.Returns(["self:read", "people:read"]);

        var handler = new GetCurrentUserHandler(currentUser);

        var result = await handler.Handle(new GetCurrentUserQuery(), CancellationToken.None);

        result.UserId.ShouldBe("sim-training-admin-001");
        result.DisplayName.ShouldBe("Simulated Training Administrator");
        result.Department.ShouldBe("Human Resources");
        result.Scopes.ShouldBe(["self:read", "people:read"]);
        result.IsSimulated.ShouldBeTrue();
    }
}
