using System.Net;
using System.Net.Http.Json;
using Shouldly;
using SkillMatrix.Application.Features.Identity;
using Xunit;

namespace SkillMatrix.IntegrationTests;

/// <summary>Covers the simulated identity scaffold end to end: token resolution and scope enforcement.</summary>
public sealed class IdentityEndToEndTests : EndToEndTestBase
{
    /// <summary>Creates the test class over the shared in-process host.</summary>
    /// <param name="factory">The factory hosting the API against an isolated in-memory database.</param>
    public IdentityEndToEndTests(TestWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Me_with_no_token_is_unauthenticated()
    {
        using var client = CreateClient(token: null);

        var response = await client.GetAsync("/api/v1/me", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Me_with_an_unknown_token_is_unauthenticated()
    {
        using var client = CreateClient("not-a-configured-token");

        var response = await client.GetAsync("/api/v1/me", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Me_with_the_system_admin_token_returns_every_scope()
    {
        using var client = CreateClient(TestWebApplicationFactory.SystemAdminToken);

        var response = await client.GetAsync("/api/v1/me", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var envelope = await ReadEnvelopeAsync<CurrentUserResult>(response, TestContext.Current.CancellationToken);
        envelope.Data.ShouldNotBeNull();
        envelope.Data.UserId.ShouldBe("test-system-admin-001");
        envelope.Data.IsSimulated.ShouldBeTrue();
        envelope.Data.Scopes.ShouldContain("org:write");
    }

    [Fact]
    public async Task Employee_token_attempting_a_system_admin_only_write_is_forbidden()
    {
        using var client = CreateClient(TestWebApplicationFactory.EmployeeToken);

        var response = await client.PostAsJsonAsync("/api/v1/plants", new
        {
            code = "PLT-999",
            name = "Should Be Forbidden",
            legalName = "N/A",
            rfc = "ABC010101AB1",
            address = "N/A",
            timeZoneId = "America/Mexico_City",
        }, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }
}
