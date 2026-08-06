using System.Net;
using System.Net.Http.Json;
using Shouldly;
using SkillMatrix.Application.Features.DocumentTypes;
using SkillMatrix.Application.Features.RiskThresholds;
using Xunit;

namespace SkillMatrix.IntegrationTests;

/// <summary>
/// Covers a document type CRUD cycle and the risk threshold set validation: a set that skips a
/// score is refused, and a complete, contiguous set succeeds.
/// </summary>
public sealed class ComplianceAndRiskEndToEndTests : EndToEndTestBase
{
    /// <summary>Creates the test class over the shared in-process host.</summary>
    /// <param name="factory">The factory hosting the API against an isolated in-memory database.</param>
    public ComplianceAndRiskEndToEndTests(TestWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Document_type_create_and_read()
    {
        using var client = CreateClient(TestWebApplicationFactory.TrainingAdminToken);
        var cancellationToken = TestContext.Current.CancellationToken;

        var createResponse = await client.PostAsJsonAsync(
            "/api/v1/document-types", new { code = "DT-E2E", name = "Signed Constancia", isLegallyRequired = true }, cancellationToken);

        createResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await ReadEnvelopeAsync<DocumentTypeResult>(createResponse, cancellationToken);

        var getResponse = await client.GetAsync($"/api/v1/document-types/{created.Data!.Id}", cancellationToken);
        getResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Risk_thresholds_reject_a_gap_and_accept_a_complete_set()
    {
        using var client = CreateClient(TestWebApplicationFactory.SystemAdminToken);
        var cancellationToken = TestContext.Current.CancellationToken;

        var withGapResponse = await client.PutAsJsonAsync("/api/v1/risk-thresholds", new
        {
            thresholds = new[]
            {
                new { minimumScore = 1, maximumScore = 12, riskLevelName = "Low", colorToken = "success" },
                new { minimumScore = 14, maximumScore = 25, riskLevelName = "High", colorToken = "danger" },
            },
        }, cancellationToken);

        withGapResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var completeSetResponse = await client.PutAsJsonAsync("/api/v1/risk-thresholds", new
        {
            thresholds = new[]
            {
                new { minimumScore = 1, maximumScore = 5, riskLevelName = "Very Low", colorToken = "success" },
                new { minimumScore = 6, maximumScore = 10, riskLevelName = "Low", colorToken = "success" },
                new { minimumScore = 11, maximumScore = 15, riskLevelName = "Medium", colorToken = "warning" },
                new { minimumScore = 16, maximumScore = 20, riskLevelName = "High", colorToken = "danger" },
                new { minimumScore = 21, maximumScore = 25, riskLevelName = "Very High", colorToken = "danger" },
            },
        }, cancellationToken);

        completeSetResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var replaced = await ReadEnvelopeAsync<List<RiskThresholdResult>>(completeSetResponse, cancellationToken);
        replaced.Data.ShouldNotBeNull();
        replaced.Data!.Count.ShouldBe(5);
    }
}
