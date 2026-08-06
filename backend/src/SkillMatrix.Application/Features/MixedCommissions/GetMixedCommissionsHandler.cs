using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>Lists mixed commissions for the requested page.</summary>
public sealed class GetMixedCommissionsHandler : IQueryHandler<GetMixedCommissionsQuery, PagedPayload<MixedCommissionResult>>
{
    private readonly IMixedCommissionRepository mixedCommissions;

    /// <summary>Creates the handler over the mixed commission repository.</summary>
    /// <param name="mixedCommissions">Data access for mixed commissions.</param>
    public GetMixedCommissionsHandler(IMixedCommissionRepository mixedCommissions) => this.mixedCommissions = mixedCommissions;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<MixedCommissionResult>> Handle(
        GetMixedCommissionsQuery query,
        CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex,
            query.PageSize,
            query.Search,
            query.IsActive,
            query.PlantId,
            CatalogSortFields.Parse(query.SortBy),
            query.SortDescending);

        var page = await mixedCommissions.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<MixedCommissionResult>(
            page.Items.Adapt<List<MixedCommissionResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
