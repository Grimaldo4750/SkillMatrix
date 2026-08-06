using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Lists departments for the requested page.</summary>
public sealed class GetDepartmentsHandler : IQueryHandler<GetDepartmentsQuery, PagedPayload<DepartmentResult>>
{
    private readonly IDepartmentRepository departments;

    /// <summary>Creates the handler over the department repository.</summary>
    /// <param name="departments">Data access for departments.</param>
    public GetDepartmentsHandler(IDepartmentRepository departments) => this.departments = departments;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<DepartmentResult>> Handle(
        GetDepartmentsQuery query,
        CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex, query.PageSize, query.Search, query.IsActive,
            query.AreaId, CatalogSortFields.Parse(query.SortBy), query.SortDescending);

        var page = await departments.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<DepartmentResult>(
            page.Items.Adapt<List<DepartmentResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
