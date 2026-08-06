using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.Employees;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories.Organization;
using SkillMatrix.Domain.Repositories.People;
using SkillMatrix.Domain.ValueObjects;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.Employees;

/// <summary>
/// Covers employee registration: CURP structural validity and global uniqueness, RFC and social
/// security number structure, employee number uniqueness scoped to the plant resolved through
/// the first assignment's production line, and the minimum-working-age rule between birth date
/// and hire date.
/// </summary>
public sealed class CreateEmployeeTests
{
    private readonly IEmployeeRepository employees = Substitute.For<IEmployeeRepository>();
    private readonly IEmployeeAssignmentRepository assignments = Substitute.For<IEmployeeAssignmentRepository>();
    private readonly IProductionLineRepository productionLines = Substitute.For<IProductionLineRepository>();
    private readonly IJobPositionLevelRepository jobPositionLevels = Substitute.For<IJobPositionLevelRepository>();
    private readonly IShiftRepository shifts = Substitute.For<IShiftRepository>();
    private readonly IClock clock = Substitute.For<IClock>();

    private readonly Guid jobPositionLevelId = Guid.CreateVersion7();
    private readonly Guid productionLineId = Guid.CreateVersion7();
    private readonly Guid shiftId = Guid.CreateVersion7();
    private readonly Guid plantId = Guid.CreateVersion7();

    public CreateEmployeeTests()
    {
        clock.Today.Returns(new DateOnly(2026, 7, 30));
        jobPositionLevels.ExistsAsync(jobPositionLevelId, Arg.Any<CancellationToken>()).Returns(true);
        productionLines.ExistsAsync(productionLineId, Arg.Any<CancellationToken>()).Returns(true);
        shifts.ExistsAsync(shiftId, Arg.Any<CancellationToken>()).Returns(true);
    }

    [Fact]
    public async Task Validation_rejects_a_malformed_curp()
    {
        var validation = Validation();

        var result = await validation.ValidateAsync(ValidCommand() with { Curp = "NOT-A-VALID-CURP" },
            TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateEmployeeCommand.Curp)
            && failure.ErrorMessage == "validation.employee.curp.invalidStructure");
    }

    [Fact]
    public async Task Validation_rejects_a_malformed_rfc()
    {
        var validation = Validation();

        var result = await validation.ValidateAsync(ValidCommand() with { Rfc = "INVALID" },
            TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateEmployeeCommand.Rfc)
            && failure.ErrorMessage == "validation.employee.rfc.invalidStructure");
    }

    [Fact]
    public async Task Validation_rejects_a_legal_entity_rfc()
    {
        // Thirteen-character natural-person structure is required; a twelve-character
        // legal-entity code must not slip through as an employee's RFC.
        var validation = Validation();

        var result = await validation.ValidateAsync(ValidCommand() with { Rfc = "ABC010101AB1" },
            TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure => failure.PropertyName == nameof(CreateEmployeeCommand.Rfc));
    }

    [Fact]
    public async Task Validation_rejects_a_malformed_social_security_number()
    {
        var validation = Validation();

        var result = await validation.ValidateAsync(ValidCommand() with { SocialSecurityNumber = "123" },
            TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateEmployeeCommand.SocialSecurityNumber)
            && failure.ErrorMessage == "validation.employee.socialSecurityNumber.invalidStructure");
    }

    [Fact]
    public async Task Validation_rejects_a_hire_date_before_the_minimum_working_age()
    {
        // Federal Labor Law: hire date must not precede birth date plus fifteen years.
        var validation = Validation();
        var command = ValidCommand() with { BirthDate = new DateOnly(2015, 1, 1), HireDate = new DateOnly(2026, 1, 1) };

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateEmployeeCommand.HireDate)
            && failure.ErrorMessage == "validation.employee.hireDate.belowMinimumWorkingAge");
    }

    [Fact]
    public async Task Validation_accepts_a_hire_date_exactly_at_the_minimum_working_age()
    {
        var validation = Validation();
        var command = ValidCommand() with { BirthDate = new DateOnly(2010, 1, 1), HireDate = new DateOnly(2025, 1, 1) };

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validation_rejects_a_birth_date_that_is_not_in_the_past()
    {
        var validation = Validation();
        var command = ValidCommand() with { BirthDate = new DateOnly(2026, 7, 30), HireDate = new DateOnly(2026, 7, 30) };

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateEmployeeCommand.BirthDate)
            && failure.ErrorMessage == "validation.employee.birthDate.mustBePast");
    }

    [Fact]
    public async Task Handle_rejects_a_curp_already_recorded_anywhere_in_the_system()
    {
        employees.CurpExistsAsync(Arg.Any<Curp>(), null, Arg.Any<CancellationToken>()).Returns(true);
        var handler = Handler();

        await Should.ThrowAsync<ConflictException>(
            async () => await handler.Handle(ValidCommand(), CancellationToken.None));

        employees.DidNotReceive().Add(Arg.Any<Employee>());
    }

    [Fact]
    public async Task Handle_rejects_an_employee_number_already_used_at_the_resolved_plant()
    {
        employees.CurpExistsAsync(Arg.Any<Curp>(), null, Arg.Any<CancellationToken>()).Returns(false);
        productionLines.ResolvePlantIdAsync(productionLineId, Arg.Any<CancellationToken>()).Returns(plantId);
        employees.EmployeeNumberExistsAsync("EMP-001", plantId, null, Arg.Any<CancellationToken>()).Returns(true);
        var handler = Handler();

        await Should.ThrowAsync<ConflictException>(
            async () => await handler.Handle(ValidCommand(), CancellationToken.None));

        employees.DidNotReceive().Add(Arg.Any<Employee>());
    }

    [Fact]
    public async Task Handle_opens_the_first_assignment_on_success()
    {
        employees.CurpExistsAsync(Arg.Any<Curp>(), null, Arg.Any<CancellationToken>()).Returns(false);
        productionLines.ResolvePlantIdAsync(productionLineId, Arg.Any<CancellationToken>()).Returns(plantId);
        employees.EmployeeNumberExistsAsync("EMP-001", plantId, null, Arg.Any<CancellationToken>()).Returns(false);
        var handler = Handler();

        var result = await handler.Handle(ValidCommand(), CancellationToken.None);

        result.EmployeeNumber.ShouldBe("EMP-001");
        employees.Received(1).Add(Arg.Any<Employee>());
        assignments.Received(1).Add(Arg.Is<EmployeeAssignment>(assignment =>
            assignment != null
            && assignment.JobPositionLevelId == jobPositionLevelId
            && assignment.ProductionLineId == productionLineId
            && assignment.ShiftId == shiftId
            && assignment.EffectiveFrom == clock.Today
            && assignment.EffectiveTo == null));
    }

    private CreateEmployeeValidation Validation() =>
        new(jobPositionLevels, productionLines, shifts, clock);

    private CreateEmployeeHandler Handler() =>
        new(employees, assignments, productionLines, clock);

    private CreateEmployeeCommand ValidCommand() => new(
        EmployeeNumber: "EMP-001",
        FirstName: "Ana",
        PaternalSurname: "García",
        MaternalSurname: "López",
        Curp: "GALA900101MDFRPN01",
        Rfc: "GALA900101LZ2",
        SocialSecurityNumber: "12345678901",
        BirthDate: new DateOnly(1990, 1, 1),
        HireDate: new DateOnly(2020, 1, 15),
        CorporateEmail: "ana.garcia@example.com",
        JobPositionLevelId: jobPositionLevelId,
        ProductionLineId: productionLineId,
        ShiftId: shiftId);
}
