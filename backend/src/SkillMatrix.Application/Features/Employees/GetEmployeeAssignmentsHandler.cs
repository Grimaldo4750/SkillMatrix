using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Reads the placement history of an employee, most recent first.</summary>
public sealed class GetEmployeeAssignmentsHandler
    : IQueryHandler<GetEmployeeAssignmentsQuery, IReadOnlyList<EmployeeAssignmentResult>>
{
    private readonly IEmployeeRepository employees;
    private readonly IEmployeeAssignmentRepository assignments;

    /// <summary>Creates the handler over the employee and assignment repositories.</summary>
    /// <param name="employees">Data access for the workforce master.</param>
    /// <param name="assignments">Data access for placement history.</param>
    public GetEmployeeAssignmentsHandler(IEmployeeRepository employees, IEmployeeAssignmentRepository assignments)
    {
        this.employees = employees;
        this.assignments = assignments;
    }

    /// <inheritdoc />
    public async ValueTask<IReadOnlyList<EmployeeAssignmentResult>> Handle(
        GetEmployeeAssignmentsQuery query,
        CancellationToken cancellationToken)
    {
        if (!await employees.ExistsAsync(query.EmployeeId, cancellationToken))
        {
            throw new NotFoundException(nameof(Employee), query.EmployeeId);
        }

        var history = await assignments.GetHistoryAsync(query.EmployeeId, cancellationToken);

        return history.Adapt<List<EmployeeAssignmentResult>>();
    }
}
