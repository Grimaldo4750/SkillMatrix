using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Lists shifts for the requested page.</summary>
public sealed class GetShiftsHandler : IQueryHandler<GetShiftsQuery, PagedPayload<ShiftResult>>
{
    private readonly IShiftRepository shifts;

    /// <summary>Creates the handler over the shift repository.</summary>
    /// <param name="shifts">Data access for shifts.</param>
    public GetShiftsHandler(IShiftRepository shifts) => this.shifts = shifts;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<ShiftResult>> Handle(GetShiftsQuery query, CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex, query.PageSize, query.Search, query.IsActive,
            query.PlantId, CatalogSortFields.Parse(query.SortBy), query.SortDescending);

        var page = await shifts.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<ShiftResult>(
            page.Items.Adapt<List<ShiftResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
