using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Repositories.Evidence;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Reads one document type by identifier.</summary>
public sealed class GetDocumentTypeByIdHandler : IQueryHandler<GetDocumentTypeByIdQuery, DocumentTypeResult>
{
    private readonly IDocumentTypeRepository documentTypes;

    /// <summary>Creates the handler over the document type repository.</summary>
    /// <param name="documentTypes">Data access for classifications of evidence documents.</param>
    public GetDocumentTypeByIdHandler(IDocumentTypeRepository documentTypes) =>
        this.documentTypes = documentTypes;

    /// <inheritdoc />
    public async ValueTask<DocumentTypeResult> Handle(
        GetDocumentTypeByIdQuery query,
        CancellationToken cancellationToken)
    {
        var documentType = await documentTypes.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(DocumentType), query.Id);

        return documentType.Adapt<DocumentTypeResult>();
    }
}
