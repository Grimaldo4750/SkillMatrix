using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Features.Employees;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories.Organization;
using SkillMatrix.Domain.Repositories.People;
using SkillMatrix.Domain.ValueObjects;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.Employees;

/// <summary>
/// Covers the assignment-history invariant from FR-027: changing the job position level,
/// production line, or shift on update closes the currently open assignment with an end date
/// and opens a new one — the previous row is never edited in place, and exactly one open
/// assignment remains afterward. Leaving all three fields unchanged opens nothing new.
/// </summary>
public sealed class EmployeeAssignmentTests
{
    private readonly IEmployeeRepository employees = Substitute.For<IEmployeeRepository>();
    private readonly IEmployeeAssignmentRepository assignments = Substitute.For<IEmployeeAssignmentRepository>();
    private readonly IProductionLineRepository productionLines = Substitute.For<IProductionLineRepository>();
    private readonly IClock clock = Substitute.For<IClock>();

    private readonly Guid jobPositionLevelId = Guid.CreateVersion7();
    private readonly Guid productionLineId = Guid.CreateVersion7();
    private readonly Guid shiftId = Guid.CreateVersion7();
    private readonly Guid plantId = Guid.CreateVersion7();
    private readonly DateOnly today = new(2026, 7, 30);
    private readonly Employee employee;

    public EmployeeAssignmentTests()
    {
        employee = ExistingEmployee();

        clock.Today.Returns(today);
        employees.GetByIdAsync(employee.Id, Arg.Any<CancellationToken>()).Returns(employee);
        employees.CurpExistsAsync(Arg.Any<Curp>(), employee.Id, Arg.Any<CancellationToken>()).Returns(false);
        productionLines.ResolvePlantIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(plantId);
        employees.EmployeeNumberExistsAsync(
            Arg.Any<string>(), Arg.Any<Guid>(), employee.Id, Arg.Any<CancellationToken>()).Returns(false);
    }

    [Fact]
    public async Task Handle_closes_the_open_assignment_and_opens_a_new_one_when_the_level_changes()
    {
        var newLevelId = Guid.CreateVersion7();
        var openAssignment = OpenAssignment();
        assignments.GetOpenAsync(employee.Id, Arg.Any<CancellationToken>()).Returns(openAssignment);

        var handler = new UpdateEmployeeHandler(employees, assignments, productionLines, clock);
        var command = ValidCommand() with { JobPositionLevelId = newLevelId, AssignmentChangeReason = "Promotion." };

        await handler.Handle(command, CancellationToken.None);

        openAssignment.EffectiveTo.ShouldBe(today);
        openAssignment.ChangeReason.ShouldBe("Promotion.");
        assignments.Received(1).Close(openAssignment);

        assignments.Received(1).Add(Arg.Is<EmployeeAssignment>(assignment =>
            assignment != null
            && assignment.JobPositionLevelId == newLevelId
            && assignment.ProductionLineId == productionLineId
            && assignment.ShiftId == shiftId
            && assignment.EffectiveFrom == today
            && assignment.EffectiveTo == null
            && assignment.ChangeReason == "Promotion."));
    }

    [Fact]
    public async Task Handle_leaves_history_untouched_when_nothing_about_the_assignment_changes()
    {
        var openAssignment = OpenAssignment();
        assignments.GetOpenAsync(employee.Id, Arg.Any<CancellationToken>()).Returns(openAssignment);

        var handler = new UpdateEmployeeHandler(employees, assignments, productionLines, clock);

        await handler.Handle(ValidCommand(), CancellationToken.None);

        assignments.DidNotReceive().Close(Arg.Any<EmployeeAssignment>());
        assignments.DidNotReceive().Add(Arg.Any<EmployeeAssignment>());
        openAssignment.EffectiveTo.ShouldBeNull();
    }

    [Fact]
    public async Task Handle_opens_a_new_assignment_without_closing_one_when_none_is_currently_open()
    {
        assignments.GetOpenAsync(employee.Id, Arg.Any<CancellationToken>()).Returns((EmployeeAssignment?)null);

        var handler = new UpdateEmployeeHandler(employees, assignments, productionLines, clock);

        await handler.Handle(ValidCommand(), CancellationToken.None);

        assignments.DidNotReceive().Close(Arg.Any<EmployeeAssignment>());
        assignments.Received(1).Add(Arg.Any<EmployeeAssignment>());
    }

    private EmployeeAssignment OpenAssignment() => new()
    {
        EmployeeId = employee.Id,
        JobPositionLevelId = jobPositionLevelId,
        ProductionLineId = productionLineId,
        ShiftId = shiftId,
        EffectiveFrom = new DateOnly(2020, 1, 15),
    };

    private static Employee ExistingEmployee() => new()
    {
        EmployeeNumber = "EMP-001",
        FirstName = "Ana",
        PaternalSurname = "García",
        Curp = Curp.Create("GALA900101MDFRPN01"),
        Rfc = Rfc.CreateForNaturalPerson("GALA900101LZ2"),
        SocialSecurityNumber = SocialSecurityNumber.Create("12345678901"),
        BirthDate = new DateOnly(1990, 1, 1),
        HireDate = new DateOnly(2020, 1, 15),
    };

    private UpdateEmployeeCommand ValidCommand() => new(
        Id: employee.Id,
        EmployeeNumber: "EMP-001",
        FirstName: "Ana",
        PaternalSurname: "García",
        MaternalSurname: null,
        Curp: "GALA900101MDFRPN01",
        Rfc: "GALA900101LZ2",
        SocialSecurityNumber: "12345678901",
        BirthDate: new DateOnly(1990, 1, 1),
        HireDate: new DateOnly(2020, 1, 15),
        CorporateEmail: null,
        JobPositionLevelId: jobPositionLevelId,
        ProductionLineId: productionLineId,
        ShiftId: shiftId,
        AssignmentChangeReason: null,
        RowVersion: []);
}
