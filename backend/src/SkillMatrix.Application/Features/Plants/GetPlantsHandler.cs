using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>Lists work centres for the requested page.</summary>
public sealed class GetPlantsHandler : IQueryHandler<GetPlantsQuery, PagedPayload<PlantResult>>
{
    private readonly IPlantRepository plants;

    /// <summary>Creates the handler over the plant repository.</summary>
    /// <param name="plants">Data access for work centres.</param>
    public GetPlantsHandler(IPlantRepository plants) => this.plants = plants;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<PlantResult>> Handle(
        GetPlantsQuery query,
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

        var page = await plants.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<PlantResult>(
            page.Items.Adapt<List<PlantResult>>(),
            page.TotalCount,
            page.PageIndex,
            page.PageSize);
    }
}
