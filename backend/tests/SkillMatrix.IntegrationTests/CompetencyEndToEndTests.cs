using System.Net;
using System.Net.Http.Json;
using Shouldly;
using SkillMatrix.Application.Features.SkillCategories;
using SkillMatrix.Application.Features.Skills;
using Xunit;

namespace SkillMatrix.IntegrationTests;

/// <summary>
/// Covers the critical-skill coverage rule end to end: a critical skill created without a
/// coverage requirement is refused, and the same skill with one requirement succeeds.
/// </summary>
public sealed class CompetencyEndToEndTests : EndToEndTestBase
{
    /// <summary>Creates the test class over the shared in-process host.</summary>
    /// <param name="factory">The factory hosting the API against an isolated in-memory database.</param>
    public CompetencyEndToEndTests(TestWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Critical_skill_without_coverage_is_rejected_and_with_coverage_succeeds()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var adminClient = CreateClient(TestWebApplicationFactory.SystemAdminToken);
        using var trainingAdminClient = CreateClient(TestWebApplicationFactory.TrainingAdminToken);

        var categoryResponse = await trainingAdminClient.PostAsJsonAsync(
            "/api/v1/skill-categories", new { code = "SC-E2E", name = "Welding" }, cancellationToken);
        var categoryId = (await ReadEnvelopeAsync<SkillCategoryResult>(categoryResponse, cancellationToken)).Data!.Id;

        var withoutCoverageResponse = await trainingAdminClient.PostAsJsonAsync("/api/v1/skills", new
        {
            skillCategoryId = categoryId,
            code = "SK-E2E",
            name = "MIG Welding",
            isCritical = true,
            expires = false,
            requiresCertification = false,
            coverageRequirements = Array.Empty<object>(),
        }, cancellationToken);

        withoutCoverageResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var plant = await adminClient.PostAsJsonAsync("/api/v1/plants", new
        {
            code = "PLT-CMP-E2E",
            name = "Competency Plant",
            legalName = "Competencias S.A. de C.V.",
            rfc = "CMP980521AB1",
            address = "Av. de las Competencias 1, Ciudad Juárez, Chihuahua",
            timeZoneId = "America/Mexico_City",
        }, cancellationToken);
        var plantId = (await ReadEnvelopeAsync<SkillMatrix.Application.Features.Plants.PlantResult>(plant, cancellationToken)).Data!.Id;

        var area = await adminClient.PostAsJsonAsync("/api/v1/areas", new { plantId, code = "A-01", name = "Manufacturing" }, cancellationToken);
        var areaId = (await ReadEnvelopeAsync<SkillMatrix.Application.Features.Areas.AreaResult>(area, cancellationToken)).Data!.Id;

        var department = await adminClient.PostAsJsonAsync("/api/v1/departments", new { areaId, code = "D-01", name = "Assembly" }, cancellationToken);
        var departmentId = (await ReadEnvelopeAsync<SkillMatrix.Application.Features.Departments.DepartmentResult>(department, cancellationToken)).Data!.Id;

        var productionLine = await adminClient.PostAsJsonAsync(
            "/api/v1/production-lines", new { departmentId, code = "PL-01", name = "Line 1" }, cancellationToken);
        var productionLineId = (await ReadEnvelopeAsync<SkillMatrix.Application.Features.ProductionLines.ProductionLineResult>(
            productionLine, cancellationToken)).Data!.Id;

        var shift = await adminClient.PostAsJsonAsync("/api/v1/shifts", new
        {
            plantId,
            code = "S-A",
            name = "Day Shift",
            startTime = "06:00:00",
            endTime = "14:00:00",
        }, cancellationToken);
        var shiftId = (await ReadEnvelopeAsync<SkillMatrix.Application.Features.Shifts.ShiftResult>(shift, cancellationToken)).Data!.Id;

        var withCoverageResponse = await trainingAdminClient.PostAsJsonAsync("/api/v1/skills", new
        {
            skillCategoryId = categoryId,
            code = "SK-E2E",
            name = "MIG Welding",
            isCritical = true,
            expires = false,
            requiresCertification = false,
            coverageRequirements = new[]
            {
                new
                {
                    productionLineId,
                    shiftId,
                    minimumProficiency = "Unassisted",
                    minimumQualifiedHeadcount = 2,
                },
            },
        }, cancellationToken);

        withCoverageResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await ReadEnvelopeAsync<SkillResult>(withCoverageResponse, cancellationToken);
        created.Data!.IsCritical.ShouldBeTrue();
    }
}
