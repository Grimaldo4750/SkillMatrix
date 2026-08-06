using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>
/// Reads the placement history of an employee, most recent first. The endpoint is reachable by a
/// caller who may read any employee and by one who may read only their own, so the narrowing
/// runs before the history is fetched.
/// </summary>
public sealed class GetEmployeeAssignmentsHandler
    : IQueryHandler<GetEmployeeAssignmentsQuery, IReadOnlyList<EmployeeAssignmentResult>>
{
    private readonly IEmployeeRepository employees;
    private readonly IEmployeeAssignmentRepository assignments;
    private readonly ISelfAccessNarrowing narrowing;

    /// <summary>Creates the handler over the repositories and the self-access narrowing.</summary>
    /// <param name="employees">Data access for the workforce master.</param>
    /// <param name="assignments">Data access for placement history.</param>
    /// <param name="narrowing">Decides whether the caller may read the requested record.</param>
    public GetEmployeeAssignmentsHandler(
        IEmployeeRepository employees,
        IEmployeeAssignmentRepository assignments,
        ISelfAccessNarrowing narrowing)
    {
        this.employees = employees;
        this.assignments = assignments;
        this.narrowing = narrowing;
    }

    /// <inheritdoc />
    public async ValueTask<IReadOnlyList<EmployeeAssignmentResult>> Handle(
        GetEmployeeAssignmentsQuery query,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        await narrowing.EnsureMayReadAsync(query.EmployeeId, cancellationToken);

        if (!await employees.ExistsAsync(query.EmployeeId, cancellationToken))
        {
            throw new NotFoundException(nameof(Employee), query.EmployeeId);
        }

        var history = await assignments.GetHistoryAsync(query.EmployeeId, cancellationToken);

        return history.Adapt<List<EmployeeAssignmentResult>>();
    }
}
