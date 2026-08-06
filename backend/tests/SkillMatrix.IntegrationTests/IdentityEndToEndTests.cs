using System.Net;
using System.Net.Http.Json;
using Shouldly;
using SkillMatrix.Api.Contracts.Identity;
using SkillMatrix.Application.Features.Identity;
using Xunit;

namespace SkillMatrix.IntegrationTests;

/// <summary>
/// Covers identity end to end: token acceptance and refusal, capability enforcement, and the
/// preserved version 1 profile alongside the current version 2 one.
/// </summary>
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

        var response = await client.GetAsync("/api/v2/me", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Me_with_an_unrecognized_token_is_unauthenticated()
    {
        using var client = CreateClient("not-a-recognized-token");

        var response = await client.GetAsync("/api/v2/me", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Me_reads_every_capability_out_of_the_repeated_permission_claims()
    {
        using var client = CreateClient(TestWebApplicationFactory.SystemAdminToken);

        var response = await client.GetAsync("/api/v2/me", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var envelope = await ReadEnvelopeAsync<CurrentUserResult>(response, TestContext.Current.CancellationToken);
        envelope.Data.ShouldNotBeNull();
        envelope.Data.UserId.ShouldBe(TestPrincipals.SystemAdmin.UserId);
        envelope.Data.TenantId.ShouldBe(TestPrincipals.PrimaryTenantId);
        envelope.Data.IsGlobalAdministrator.ShouldBeFalse();
        envelope.Data.Capabilities.ShouldContain("org.write");
        envelope.Data.Capabilities.ShouldContain("self.read");
    }

    [Fact]
    public async Task Me_reports_no_employee_for_an_account_linked_to_none()
    {
        using var client = CreateClient(TestWebApplicationFactory.EmployeeToken);

        var response = await client.GetAsync("/api/v2/me", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var envelope = await ReadEnvelopeAsync<CurrentUserResult>(response, TestContext.Current.CancellationToken);
        envelope.Data.ShouldNotBeNull();
        envelope.Data.EmployeeId.ShouldBeNull();
        envelope.Data.Department.ShouldBeNull();
    }

    [Fact]
    public async Task Version_one_of_me_still_serves_its_original_field_set()
    {
        using var client = CreateClient(TestWebApplicationFactory.SystemAdminToken);

        var response = await client.GetAsync("/api/v1/me", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var envelope = await ReadEnvelopeAsync<CurrentUserV1Response>(response, TestContext.Current.CancellationToken);
        envelope.Data.ShouldNotBeNull();
        envelope.Data.UserId.ShouldBe(TestPrincipals.SystemAdmin.UserId);
        envelope.Data.Department.ShouldBe(string.Empty);
        envelope.Data.EmployeeId.ShouldBeNull();
        envelope.Data.IsSimulated.ShouldBeFalse();
        envelope.Data.Scopes.ShouldContain("org.write");
    }

    [Fact]
    public async Task A_caller_without_the_write_capability_is_forbidden()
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
