using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Lists employees for the requested page.</summary>
public sealed class GetEmployeesHandler : IQueryHandler<GetEmployeesQuery, PagedPayload<EmployeeResult>>
{
    private readonly IEmployeeRepository employees;

    /// <summary>Creates the handler over the employee repository.</summary>
    /// <param name="employees">Data access for the workforce master.</param>
    public GetEmployeesHandler(IEmployeeRepository employees) => this.employees = employees;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<EmployeeResult>> Handle(
        GetEmployeesQuery query,
        CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex,
            query.PageSize,
            query.Search,
            query.IsActive,
            ParentId: null,
            CatalogSortFields.Parse(query.SortBy),
            query.SortDescending);

        var page = await employees.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<EmployeeResult>(
            page.Items.Adapt<List<EmployeeResult>>(),
            page.TotalCount,
            page.PageIndex,
            page.PageSize);
    }
}
