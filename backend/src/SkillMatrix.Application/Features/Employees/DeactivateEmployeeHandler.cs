using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>
/// Deactivates an employee, rejecting the request when it is already inactive. Unlike an
/// organization catalog, no dependency guard runs here: every training, skill, and certification
/// record attached to the worker is meant to survive deactivation untouched.
/// </summary>
public sealed class DeactivateEmployeeHandler : ICommandHandler<DeactivateEmployeeCommand, EmployeeResult>
{
    private readonly IEmployeeRepository employees;

    /// <summary>Creates the handler over the employee repository.</summary>
    /// <param name="employees">Data access for the workforce master.</param>
    public DeactivateEmployeeHandler(IEmployeeRepository employees) => this.employees = employees;

    /// <inheritdoc />
    public async ValueTask<EmployeeResult> Handle(
        DeactivateEmployeeCommand command,
        CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), command.Id);

        if (!employee.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        employees.SetExpectedVersion(employee, command.RowVersion);
        employee.Deactivate();
        employees.Update(employee);

        return employee.Adapt<EmployeeResult>();
    }
}
