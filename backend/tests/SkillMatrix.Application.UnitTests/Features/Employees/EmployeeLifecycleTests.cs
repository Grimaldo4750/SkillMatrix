using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.Employees;
using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories.People;
using SkillMatrix.Domain.ValueObjects;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.Employees;

/// <summary>
/// Covers deactivation, reactivation, and termination of an employee. Employee is a regulated
/// entity per <see cref="RegulatedEntities" />, so no hard-delete use case exists for it at
/// all — deactivation is the only removal path, and termination is the specialized case that
/// also closes the open assignment.
/// </summary>
public sealed class EmployeeLifecycleTests
{
    private readonly IEmployeeRepository employees = Substitute.For<IEmployeeRepository>();
    private readonly IEmployeeAssignmentRepository assignments = Substitute.For<IEmployeeAssignmentRepository>();

    [Fact]
    public void Employee_is_regulated_and_never_exposes_a_hard_delete_use_case()
    {
        RegulatedEntities.IsRegulated(typeof(Employee)).ShouldBeTrue();
        RegulatedEntities.AllowsHardDelete(typeof(Employee)).ShouldBeFalse();
    }

    [Fact]
    public async Task Deactivate_rejects_an_already_inactive_employee()
    {
        var employee = NewEmployee();
        employee.Deactivate();
        employees.GetByIdAsync(employee.Id, Arg.Any<CancellationToken>()).Returns(employee);

        var handler = new DeactivateEmployeeHandler(employees);
        var command = new DeactivateEmployeeCommand(employee.Id, "Leave of absence.", employee.RowVersion);

        await Should.ThrowAsync<ConflictException>(
            async () => await handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Terminate_rejects_a_termination_date_before_the_hire_date()
    {
        var employee = NewEmployee();
        employees.GetByIdAsync(employee.Id, Arg.Any<CancellationToken>()).Returns(employee);

        var handler = new TerminateEmployeeHandler(employees, assignments);
        var command = new TerminateEmployeeCommand(
            employee.Id, employee.HireDate.AddDays(-1), "Resignation.", employee.RowVersion);

        var exception = await Should.ThrowAsync<BusinessRuleViolationException>(
            async () => await handler.Handle(command, CancellationToken.None));

        exception.TranslationKey.ShouldBe("error.employee.terminationDateBeforeHireDate");
    }

    [Fact]
    public async Task Terminate_closes_the_open_assignment_and_deactivates_the_employee()
    {
        var employee = NewEmployee();
        employees.GetByIdAsync(employee.Id, Arg.Any<CancellationToken>()).Returns(employee);

        var openAssignment = new EmployeeAssignment
        {
            EmployeeId = employee.Id,
            JobPositionLevelId = Guid.CreateVersion7(),
            ProductionLineId = Guid.CreateVersion7(),
            ShiftId = Guid.CreateVersion7(),
            EffectiveFrom = employee.HireDate,
        };
        assignments.GetOpenAsync(employee.Id, Arg.Any<CancellationToken>()).Returns(openAssignment);

        var handler = new TerminateEmployeeHandler(employees, assignments);
        var terminationDate = employee.HireDate.AddYears(1);
        var command = new TerminateEmployeeCommand(employee.Id, terminationDate, "Resignation.", employee.RowVersion);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsActive.ShouldBeFalse();
        result.TerminationDate.ShouldBe(terminationDate);
        openAssignment.EffectiveTo.ShouldBe(terminationDate);
        openAssignment.ChangeReason.ShouldBe("Resignation.");
        assignments.Received(1).Close(openAssignment);
    }

    private static Employee NewEmployee() => new()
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
}
