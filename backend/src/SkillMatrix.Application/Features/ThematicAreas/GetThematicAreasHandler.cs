using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.ThematicAreas;

/// <summary>Lists official thematic areas for the requested page.</summary>
public sealed class GetThematicAreasHandler : IQueryHandler<GetThematicAreasQuery, PagedPayload<ThematicAreaResult>>
{
    private readonly IThematicAreaRepository thematicAreas;

    /// <summary>Creates the handler over the thematic area repository.</summary>
    /// <param name="thematicAreas">Data access for the official thematic-area catalog.</param>
    public GetThematicAreasHandler(IThematicAreaRepository thematicAreas) => this.thematicAreas = thematicAreas;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<ThematicAreaResult>> Handle(
        GetThematicAreasQuery query,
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

        var page = await thematicAreas.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<ThematicAreaResult>(
            page.Items.Adapt<List<ThematicAreaResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
