using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Reads one employee by identifier.</summary>
public sealed class GetEmployeeByIdHandler : IQueryHandler<GetEmployeeByIdQuery, EmployeeResult>
{
    private readonly IEmployeeRepository employees;

    /// <summary>Creates the handler over the employee repository.</summary>
    /// <param name="employees">Data access for the workforce master.</param>
    public GetEmployeeByIdHandler(IEmployeeRepository employees) => this.employees = employees;

    /// <inheritdoc />
    public async ValueTask<EmployeeResult> Handle(GetEmployeeByIdQuery query, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), query.Id);

        return employee.Adapt<EmployeeResult>();
    }
}
