using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Repositories.Evidence;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Creates a document type, rejecting a code already in use.</summary>
public sealed class CreateDocumentTypeHandler : ICommandHandler<CreateDocumentTypeCommand, DocumentTypeResult>
{
    private readonly IDocumentTypeRepository documentTypes;

    /// <summary>Creates the handler over the document type repository.</summary>
    /// <param name="documentTypes">Data access for classifications of evidence documents.</param>
    public CreateDocumentTypeHandler(IDocumentTypeRepository documentTypes) =>
        this.documentTypes = documentTypes;

    /// <inheritdoc />
    public async ValueTask<DocumentTypeResult> Handle(
        CreateDocumentTypeCommand command,
        CancellationToken cancellationToken)
    {
        if (await documentTypes.CodeExistsAsync(command.Code, scopeId: null, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.documentType.code.notUnique");
        }

        var documentType = new DocumentType
        {
            Code = command.Code,
            Name = command.Name,
            IsLegallyRequired = command.IsLegallyRequired,
        };

        documentTypes.Add(documentType);

        return documentType.Adapt<DocumentTypeResult>();
    }
}
