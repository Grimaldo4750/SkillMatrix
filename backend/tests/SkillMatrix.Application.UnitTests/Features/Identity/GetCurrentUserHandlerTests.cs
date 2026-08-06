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
    public async Task Handle_projects_the_caller_described_by_the_token()
    {
        var tenantId = Guid.NewGuid();
        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.UserId.Returns("a1b2c3d4-e5f6-7890-abcd-ef1234567890");
        currentUser.DisplayName.Returns("Training Administrator");
        currentUser.Email.Returns("training.admin@acme.com");
        currentUser.TenantId.Returns(tenantId);
        currentUser.IsGlobalAdministrator.Returns(false);
        currentUser.Capabilities.Returns(["self.read", "people.read"]);

        var handler = new GetCurrentUserHandler(currentUser);

        var result = await handler.Handle(new GetCurrentUserQuery(), CancellationToken.None);

        result.UserId.ShouldBe("a1b2c3d4-e5f6-7890-abcd-ef1234567890");
        result.DisplayName.ShouldBe("Training Administrator");
        result.Email.ShouldBe("training.admin@acme.com");
        result.TenantId.ShouldBe(tenantId);
        result.Capabilities.ShouldBe(["self.read", "people.read"]);
        result.IsGlobalAdministrator.ShouldBeFalse();
    }

    [Fact]
    public async Task Handle_reports_no_employee_for_an_account_linked_to_none()
    {
        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.UserId.Returns("a1b2c3d4-e5f6-7890-abcd-ef1234567890");
        currentUser.Capabilities.Returns(["self.read"]);

        var handler = new GetCurrentUserHandler(currentUser);

        var result = await handler.Handle(new GetCurrentUserQuery(), CancellationToken.None);

        result.EmployeeId.ShouldBeNull();
        result.Department.ShouldBeNull();
    }
}
