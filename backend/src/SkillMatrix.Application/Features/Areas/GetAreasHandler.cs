using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Lists areas for the requested page.</summary>
public sealed class GetAreasHandler : IQueryHandler<GetAreasQuery, PagedPayload<AreaResult>>
{
    private readonly IAreaRepository areas;

    /// <summary>Creates the handler over the area repository.</summary>
    /// <param name="areas">Data access for areas.</param>
    public GetAreasHandler(IAreaRepository areas) => this.areas = areas;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<AreaResult>> Handle(GetAreasQuery query, CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex, query.PageSize, query.Search, query.IsActive,
            query.PlantId, CatalogSortFields.Parse(query.SortBy), query.SortDescending);

        var page = await areas.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<AreaResult>(
            page.Items.Adapt<List<AreaResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
