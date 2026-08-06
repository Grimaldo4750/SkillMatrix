using System.Net;
using System.Net.Http.Json;
using Shouldly;
using SkillMatrix.Application.Features.Employees;
using Xunit;

namespace SkillMatrix.IntegrationTests;

/// <summary>Covers employee registration end to end: a successful creation and a malformed CURP.</summary>
public sealed class PeopleEndToEndTests : EndToEndTestBase
{
    /// <summary>Creates the test class over the shared in-process host.</summary>
    /// <param name="factory">The factory hosting the API against an isolated in-memory database.</param>
    public PeopleEndToEndTests(TestWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Create_employee_opens_one_assignment_and_rejects_a_malformed_curp()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var adminClient = CreateClient(TestWebApplicationFactory.SystemAdminToken);
        using var trainingAdminClient = CreateClient(TestWebApplicationFactory.TrainingAdminToken);

        var (jobPositionLevelId, productionLineId, shiftId) = await BuildOrganizationChainAsync(adminClient, cancellationToken);

        var createResponse = await trainingAdminClient.PostAsJsonAsync("/api/v1/employees", new
        {
            employeeNumber = "EMP-E2E-1",
            firstName = "Ana",
            paternalSurname = "García",
            curp = "GALA900101MDFRPN01",
            rfc = "GALA900101LZ2",
            socialSecurityNumber = "12345678901",
            birthDate = "1990-01-01",
            hireDate = "2020-01-15",
            jobPositionLevelId,
            productionLineId,
            shiftId,
        }, cancellationToken);

        createResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        var created = await ReadEnvelopeAsync<EmployeeResult>(createResponse, cancellationToken);

        var assignmentsResponse = await trainingAdminClient.GetAsync(
            $"/api/v1/employees/{created.Data!.Id}/assignments", cancellationToken);

        assignmentsResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var assignments = await ReadEnvelopeAsync<List<EmployeeAssignmentResult>>(assignmentsResponse, cancellationToken);
        assignments.Data.ShouldHaveSingleItem();
        assignments.Data![0].EffectiveTo.ShouldBeNull();

        var invalidCurpResponse = await trainingAdminClient.PostAsJsonAsync("/api/v1/employees", new
        {
            employeeNumber = "EMP-E2E-2",
            firstName = "Beatriz",
            paternalSurname = "Martínez",
            curp = "NOT-A-VALID-CURP",
            rfc = "MALB910202M39",
            socialSecurityNumber = "10987654321",
            birthDate = "1991-02-02",
            hireDate = "2021-03-01",
            jobPositionLevelId,
            productionLineId,
            shiftId,
        }, cancellationToken);

        invalidCurpResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var invalid = await ReadEnvelopeAsync<EmployeeResult>(invalidCurpResponse, cancellationToken);
        invalid.Errors.ShouldNotBeNull();
        invalid.Errors!.ShouldContain(error => error.Field == "curp");
    }

    private static async Task<(Guid JobPositionLevelId, Guid ProductionLineId, Guid ShiftId)> BuildOrganizationChainAsync(
        HttpClient client,
        CancellationToken cancellationToken)
    {
        var plant = await client.PostAsJsonAsync("/api/v1/plants", new
        {
            code = $"PLT-{Guid.NewGuid():N}"[..12],
            name = "People Test Plant",
            legalName = "Personal de Prueba S.A. de C.V.",
            rfc = "PTP980521AB1",
            address = "Av. de las Personas 100, Ciudad Juárez, Chihuahua",
            timeZoneId = "America/Mexico_City",
        }, cancellationToken);
        var plantId = (await ReadEnvelopeAsync<SkillMatrix.Application.Features.Plants.PlantResult>(plant, cancellationToken)).Data!.Id;

        var area = await client.PostAsJsonAsync("/api/v1/areas", new { plantId, code = "A-01", name = "Manufacturing" }, cancellationToken);
        var areaId = (await ReadEnvelopeAsync<SkillMatrix.Application.Features.Areas.AreaResult>(area, cancellationToken)).Data!.Id;

        var department = await client.PostAsJsonAsync("/api/v1/departments", new { areaId, code = "D-01", name = "Assembly" }, cancellationToken);
        var departmentId = (await ReadEnvelopeAsync<SkillMatrix.Application.Features.Departments.DepartmentResult>(department, cancellationToken)).Data!.Id;

        var productionLine = await client.PostAsJsonAsync(
            "/api/v1/production-lines", new { departmentId, code = "PL-01", name = "Line 1" }, cancellationToken);
        var productionLineId = (await ReadEnvelopeAsync<SkillMatrix.Application.Features.ProductionLines.ProductionLineResult>(
            productionLine, cancellationToken)).Data!.Id;

        var shift = await client.PostAsJsonAsync("/api/v1/shifts", new
        {
            plantId,
            code = "S-A",
            name = "Day Shift",
            startTime = "06:00:00",
            endTime = "14:00:00",
        }, cancellationToken);
        var shiftId = (await ReadEnvelopeAsync<SkillMatrix.Application.Features.Shifts.ShiftResult>(shift, cancellationToken)).Data!.Id;

        var jobPosition = await client.PostAsJsonAsync(
            "/api/v1/job-positions", new { departmentId, code = "JP-01", name = "Assembly Operator" }, cancellationToken);
        var jobPositionId = (await ReadEnvelopeAsync<SkillMatrix.Application.Features.JobPositions.JobPositionResult>(
            jobPosition, cancellationToken)).Data!.Id;

        var level = await client.PostAsJsonAsync(
            $"/api/v1/job-positions/{jobPositionId}/levels", new { code = "A", name = "Level A", ordinal = 1 }, cancellationToken);
        var levelId = (await ReadEnvelopeAsync<SkillMatrix.Application.Features.JobPositionLevels.JobPositionLevelResult>(
            level, cancellationToken)).Data!.Id;

        return (levelId, productionLineId, shiftId);
    }
}
