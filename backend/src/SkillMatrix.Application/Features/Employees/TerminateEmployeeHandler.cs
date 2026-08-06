using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>
/// Ends the employment relationship in one operation: records the termination date, closes the
/// currently open assignment as of that date, and deactivates the employee.
/// </summary>
public sealed class TerminateEmployeeHandler : ICommandHandler<TerminateEmployeeCommand, EmployeeResult>
{
    private readonly IEmployeeRepository employees;
    private readonly IEmployeeAssignmentRepository assignments;

    /// <summary>Creates the handler over the employee and assignment repositories.</summary>
    /// <param name="employees">Data access for the workforce master.</param>
    /// <param name="assignments">Data access for placement history.</param>
    public TerminateEmployeeHandler(IEmployeeRepository employees, IEmployeeAssignmentRepository assignments)
    {
        this.employees = employees;
        this.assignments = assignments;
    }

    /// <inheritdoc />
    public async ValueTask<EmployeeResult> Handle(TerminateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), command.Id);

        if (!employee.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        if (command.TerminationDate < employee.HireDate)
        {
            throw new BusinessRuleViolationException("error.employee.terminationDateBeforeHireDate");
        }

        employees.SetExpectedVersion(employee, command.RowVersion);
        employee.TerminationDate = command.TerminationDate;
        employee.Deactivate();
        employees.Update(employee);

        var openAssignment = await assignments.GetOpenAsync(employee.Id, cancellationToken);

        if (openAssignment is not null)
        {
            openAssignment.EffectiveTo = command.TerminationDate;
            openAssignment.ChangeReason = command.Reason;
            assignments.Close(openAssignment);
        }

        return employee.Adapt<EmployeeResult>();
    }
}
