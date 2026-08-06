using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>Lists official specific occupations for the requested page.</summary>
public sealed class GetSpecificOccupationsHandler : IQueryHandler<GetSpecificOccupationsQuery, PagedPayload<SpecificOccupationResult>>
{
    private readonly ISpecificOccupationRepository specificOccupations;

    /// <summary>Creates the handler over the specific occupation repository.</summary>
    /// <param name="specificOccupations">Data access for the official specific-occupation catalog.</param>
    public GetSpecificOccupationsHandler(ISpecificOccupationRepository specificOccupations) => this.specificOccupations = specificOccupations;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<SpecificOccupationResult>> Handle(
        GetSpecificOccupationsQuery query,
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

        var page = await specificOccupations.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<SpecificOccupationResult>(
            page.Items.Adapt<List<SpecificOccupationResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
