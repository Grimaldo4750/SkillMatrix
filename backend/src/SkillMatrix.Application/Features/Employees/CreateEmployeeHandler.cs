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
/// Registers a worker, rejecting a CURP already recorded anywhere in the system and an employee
/// number already used at the plant of the first assignment, then opens that assignment in the
/// same operation.
/// </summary>
public sealed class CreateEmployeeHandler : ICommandHandler<CreateEmployeeCommand, EmployeeResult>
{
    private readonly IEmployeeRepository employees;
    private readonly IEmployeeAssignmentRepository assignments;
    private readonly IProductionLineRepository productionLines;
    private readonly IClock clock;

    /// <summary>Creates the handler over the repositories the registration needs and the clock.</summary>
    /// <param name="employees">Data access for the workforce master.</param>
    /// <param name="assignments">Data access for placement history.</param>
    /// <param name="productionLines">Data access for production lines, used to resolve the plant.</param>
    /// <param name="clock">Source of the current date, used to open the first assignment.</param>
    public CreateEmployeeHandler(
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
    public async ValueTask<EmployeeResult> Handle(CreateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var curp = Curp.Create(command.Curp);

        if (await employees.CurpExistsAsync(curp, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.employee.curp.notUnique");
        }

        var plantId = await productionLines.ResolvePlantIdAsync(command.ProductionLineId, cancellationToken);

        if (await employees.EmployeeNumberExistsAsync(
            command.EmployeeNumber, plantId ?? Guid.Empty, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.employee.employeeNumber.notUnique");
        }

        var employee = new Employee
        {
            EmployeeNumber = command.EmployeeNumber,
            FirstName = command.FirstName,
            PaternalSurname = command.PaternalSurname,
            MaternalSurname = command.MaternalSurname,
            Curp = curp,
            Rfc = Rfc.CreateForNaturalPerson(command.Rfc),
            SocialSecurityNumber = SocialSecurityNumber.Create(command.SocialSecurityNumber),
            BirthDate = command.BirthDate,
            HireDate = command.HireDate,
            CorporateEmail = command.CorporateEmail,
        };

        employees.Add(employee);

        assignments.Add(new EmployeeAssignment
        {
            EmployeeId = employee.Id,
            JobPositionLevelId = command.JobPositionLevelId,
            ProductionLineId = command.ProductionLineId,
            ShiftId = command.ShiftId,
            EffectiveFrom = clock.Today,
        });

        return employee.Adapt<EmployeeResult>();
    }
}
