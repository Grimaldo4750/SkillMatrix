using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories.Organization;
using SkillMatrix.Domain.Repositories.People;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>
/// Replaces the writable fields of an employee, rejecting a CURP or employee number already
/// used by another worker. A change to the job position level, production line, or shift closes
/// the currently open assignment and opens a new one; the row is never edited in place.
/// </summary>
public sealed class UpdateEmployeeHandler : ICommandHandler<UpdateEmployeeCommand, EmployeeResult>
{
    private readonly IEmployeeRepository employees;
    private readonly IEmployeeAssignmentRepository assignments;
    private readonly IProductionLineRepository productionLines;
    private readonly IClock clock;

    /// <summary>Creates the handler over the repositories the update needs and the clock.</summary>
    /// <param name="employees">Data access for the workforce master.</param>
    /// <param name="assignments">Data access for placement history.</param>
    /// <param name="productionLines">Data access for production lines, used to resolve the plant.</param>
    /// <param name="clock">Source of the current date, used to close and open an assignment.</param>
    public UpdateEmployeeHandler(
        IEmployeeRepository employees,
        IEmployeeAssignmentRepository assignments,
        IProductionLineRepository productionLines,
        IClock clock)
    {
        this.employees = employees;
        this.assignments = assignments;
        this.productionLines = productionLines;
        this.clock = clock;
    }

    /// <inheritdoc />
    public async ValueTask<EmployeeResult> Handle(UpdateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), command.Id);

        var curp = Curp.Create(command.Curp);

        if (await employees.CurpExistsAsync(curp, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.employee.curp.notUnique");
        }

        var plantId = await productionLines.ResolvePlantIdAsync(command.ProductionLineId, cancellationToken);

        if (await employees.EmployeeNumberExistsAsync(
            command.EmployeeNumber, plantId ?? Guid.Empty, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.employee.employeeNumber.notUnique");
        }

        employees.SetExpectedVersion(employee, command.RowVersion);

        employee.EmployeeNumber = command.EmployeeNumber;
        employee.FirstName = command.FirstName;
        employee.PaternalSurname = command.PaternalSurname;
        employee.MaternalSurname = command.MaternalSurname;
        employee.Curp = curp;
        employee.Rfc = Rfc.CreateForNaturalPerson(command.Rfc);
        employee.SocialSecurityNumber = SocialSecurityNumber.Create(command.SocialSecurityNumber);
        employee.BirthDate = command.BirthDate;
        employee.HireDate = command.HireDate;
        employee.CorporateEmail = command.CorporateEmail;

        var openAssignment = await assignments.GetOpenAsync(employee.Id, cancellationToken);

        var assignmentChanged = openAssignment is null
            || openAssignment.JobPositionLevelId != command.JobPositionLevelId
            || openAssignment.ProductionLineId != command.ProductionLineId
            || openAssignment.ShiftId != command.ShiftId;

        if (assignmentChanged)
        {
            if (openAssignment is not null)
            {
                openAssignment.EffectiveTo = clock.Today;
                openAssignment.ChangeReason = command.AssignmentChangeReason;
                assignments.Close(openAssignment);
            }

            assignments.Add(new EmployeeAssignment
            {
                EmployeeId = employee.Id,
                JobPositionLevelId = command.JobPositionLevelId,
                ProductionLineId = command.ProductionLineId,
                ShiftId = command.ShiftId,
                EffectiveFrom = clock.Today,
                ChangeReason = command.AssignmentChangeReason,
            });
        }

        employees.Update(employee);

        return employee.Adapt<EmployeeResult>();
    }
}
