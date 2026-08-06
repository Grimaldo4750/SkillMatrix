using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Restores a deactivated employee. An employee has no parent, so there is no parent-inactive rule to check.</summary>
public sealed class ActivateEmployeeHandler : ICommandHandler<ActivateEmployeeCommand, EmployeeResult>
{
    private readonly IEmployeeRepository employees;

    /// <summary>Creates the handler over the employee repository.</summary>
    /// <param name="employees">Data access for the workforce master.</param>
    public ActivateEmployeeHandler(IEmployeeRepository employees) => this.employees = employees;

    /// <inheritdoc />
    public async ValueTask<EmployeeResult> Handle(ActivateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), command.Id);

        if (employee.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        employees.SetExpectedVersion(employee, command.RowVersion);
        employee.Activate();
        employees.Update(employee);

        return employee.Adapt<EmployeeResult>();
    }
}
