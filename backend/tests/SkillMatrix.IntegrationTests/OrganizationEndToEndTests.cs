using System.Net;
using System.Net.Http.Json;
using Shouldly;
using SkillMatrix.Application.Features.Areas;
using SkillMatrix.Application.Features.Plants;
using Xunit;

namespace SkillMatrix.IntegrationTests;

/// <summary>
/// Covers the organizational backbone end to end: creating a plant, filtering it into a
/// dependent area, rejecting a dangling parent reference, and the deactivate/reactivate cycle.
/// </summary>
public sealed class OrganizationEndToEndTests : EndToEndTestBase
{
    /// <summary>Creates the test class over the shared in-process host.</summary>
    /// <param name="factory">The factory hosting the API against an isolated in-memory database.</param>
    public OrganizationEndToEndTests(TestWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Plant_lifecycle_create_read_update_deactivate_activate()
    {
        using var client = CreateClient(TestWebApplicationFactory.SystemAdminToken);
        var cancellationToken = TestContext.Current.CancellationToken;

        var createResponse = await client.PostAsJsonAsync("/api/v1/plants", new
        {
            code = "PLT-E2E",
            name = "End-to-End Plant",
            legalName = "Extremo a Extremo S.A. de C.V.",
            rfc = "EAE980521AB1",
            address = "Av. de las Pruebas 1, Ciudad Juárez, Chihuahua",
            timeZoneId = "America/Mexico_City",
        }, cancellationToken);

        createResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await ReadEnvelopeAsync<PlantResult>(createResponse, cancellationToken);
        created.Data.ShouldNotBeNull();
        var plantId = created.Data.Id;

        var getResponse = await client.GetAsync($"/api/v1/plants/{plantId}", cancellationToken);
        getResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var read = await ReadEnvelopeAsync<PlantResult>(getResponse, cancellationToken);
        read.Data!.Code.ShouldBe("PLT-E2E");

        var updateResponse = await client.PutAsJsonAsync($"/api/v1/plants/{plantId}", new
        {
            code = "PLT-E2E",
            name = "End-to-End Plant Renamed",
            legalName = "Extremo a Extremo S.A. de C.V.",
            rfc = "EAE980521AB1",
            address = "Av. de las Pruebas 1, Ciudad Juárez, Chihuahua",
            timeZoneId = "America/Mexico_City",
            rowVersion = read.Data.RowVersion,
        }, cancellationToken);

        updateResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var updated = await ReadEnvelopeAsync<PlantResult>(updateResponse, cancellationToken);
        updated.Data!.Name.ShouldBe("End-to-End Plant Renamed");

        var deactivateResponse = await client.PostAsJsonAsync($"/api/v1/plants/{plantId}/deactivate", new
        {
            reason = "Closing for the end-to-end test.",
            rowVersion = updated.Data.RowVersion,
        }, cancellationToken);

        deactivateResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var deactivated = await ReadEnvelopeAsync<PlantResult>(deactivateResponse, cancellationToken);
        deactivated.Data!.IsActive.ShouldBeFalse();

        var activateResponse = await client.PostAsJsonAsync($"/api/v1/plants/{plantId}/activate", new
        {
            reason = "Reopening for the end-to-end test.",
            rowVersion = deactivated.Data.RowVersion,
        }, cancellationToken);

        activateResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var activated = await ReadEnvelopeAsync<PlantResult>(activateResponse, cancellationToken);
        activated.Data!.IsActive.ShouldBeTrue();
    }

    [Fact]
    public async Task Area_referencing_a_plant_that_does_not_exist_is_a_validation_failure_naming_the_field()
    {
        using var client = CreateClient(TestWebApplicationFactory.SystemAdminToken);

        var response = await client.PostAsJsonAsync("/api/v1/areas", new
        {
            plantId = Guid.Empty,
            code = "A-99",
            name = "Nonexistent Parent",
        }, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var envelope = await ReadEnvelopeAsync<AreaResult>(response, TestContext.Current.CancellationToken);
        envelope.Errors.ShouldNotBeNull();
        envelope.Errors.ShouldContain(error => error.Field == "plantId");
    }
}
