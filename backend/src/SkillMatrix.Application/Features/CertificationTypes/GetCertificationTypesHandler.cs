using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Lists certification types for the requested page.</summary>
public sealed class GetCertificationTypesHandler
    : IQueryHandler<GetCertificationTypesQuery, PagedPayload<CertificationTypeResult>>
{
    private readonly ICertificationTypeRepository certificationTypes;

    /// <summary>Creates the handler over the certification type repository.</summary>
    /// <param name="certificationTypes">Data access for kinds of certification.</param>
    public GetCertificationTypesHandler(ICertificationTypeRepository certificationTypes) =>
        this.certificationTypes = certificationTypes;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<CertificationTypeResult>> Handle(
        GetCertificationTypesQuery query,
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

        var page = await certificationTypes.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<CertificationTypeResult>(
            page.Items.Adapt<List<CertificationTypeResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
