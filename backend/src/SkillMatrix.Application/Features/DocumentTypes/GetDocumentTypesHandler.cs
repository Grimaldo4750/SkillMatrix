using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Evidence;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Lists document types for the requested page.</summary>
public sealed class GetDocumentTypesHandler
    : IQueryHandler<GetDocumentTypesQuery, PagedPayload<DocumentTypeResult>>
{
    private readonly IDocumentTypeRepository documentTypes;

    /// <summary>Creates the handler over the document type repository.</summary>
    /// <param name="documentTypes">Data access for classifications of evidence documents.</param>
    public GetDocumentTypesHandler(IDocumentTypeRepository documentTypes) =>
        this.documentTypes = documentTypes;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<DocumentTypeResult>> Handle(
        GetDocumentTypesQuery query,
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

        var page = await documentTypes.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<DocumentTypeResult>(
            page.Items.Adapt<List<DocumentTypeResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
