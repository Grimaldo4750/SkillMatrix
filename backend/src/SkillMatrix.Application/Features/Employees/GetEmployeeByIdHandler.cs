using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>
/// Reads one employee by identifier. The endpoint is reachable by a caller who may read any
/// employee and by one who may read only their own, so the narrowing runs before the record is
/// fetched.
/// </summary>
public sealed class GetEmployeeByIdHandler : IQueryHandler<GetEmployeeByIdQuery, EmployeeResult>
{
    private readonly IEmployeeRepository employees;
    private readonly ISelfAccessNarrowing narrowing;

    /// <summary>Creates the handler over the employee repository and the self-access narrowing.</summary>
    /// <param name="employees">Data access for the workforce master.</param>
    /// <param name="narrowing">Decides whether the caller may read the requested record.</param>
    public GetEmployeeByIdHandler(IEmployeeRepository employees, ISelfAccessNarrowing narrowing)
    {
        this.employees = employees;
        this.narrowing = narrowing;
    }

    /// <inheritdoc />
    public async ValueTask<EmployeeResult> Handle(GetEmployeeByIdQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        await narrowing.EnsureMayReadAsync(query.Id, cancellationToken);

        var employee = await employees.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), query.Id);

        return employee.Adapt<EmployeeResult>();
    }
}
