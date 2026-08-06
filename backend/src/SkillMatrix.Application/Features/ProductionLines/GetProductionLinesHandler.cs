using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Lists production lines for the requested page.</summary>
public sealed class GetProductionLinesHandler
    : IQueryHandler<GetProductionLinesQuery, PagedPayload<ProductionLineResult>>
{
    private readonly IProductionLineRepository productionLines;

    /// <summary>Creates the handler over the production line repository.</summary>
    /// <param name="productionLines">Data access for production lines.</param>
    public GetProductionLinesHandler(IProductionLineRepository productionLines) =>
        this.productionLines = productionLines;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<ProductionLineResult>> Handle(
        GetProductionLinesQuery query,
        CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex, query.PageSize, query.Search, query.IsActive,
            query.DepartmentId, CatalogSortFields.Parse(query.SortBy), query.SortDescending);

        var page = await productionLines.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<ProductionLineResult>(
            page.Items.Adapt<List<ProductionLineResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
