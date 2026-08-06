using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Repositories.Evidence;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Replaces the writable fields of a document type, rejecting a code already in use.</summary>
public sealed class UpdateDocumentTypeHandler : ICommandHandler<UpdateDocumentTypeCommand, DocumentTypeResult>
{
    private readonly IDocumentTypeRepository documentTypes;

    /// <summary>Creates the handler over the document type repository.</summary>
    /// <param name="documentTypes">Data access for classifications of evidence documents.</param>
    public UpdateDocumentTypeHandler(IDocumentTypeRepository documentTypes) =>
        this.documentTypes = documentTypes;

    /// <inheritdoc />
    public async ValueTask<DocumentTypeResult> Handle(
        UpdateDocumentTypeCommand command,
        CancellationToken cancellationToken)
    {
        var documentType = await documentTypes.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(DocumentType), command.Id);

        if (await documentTypes.CodeExistsAsync(command.Code, scopeId: null, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.documentType.code.notUnique");
        }

        documentTypes.SetExpectedVersion(documentType, command.RowVersion);

        documentType.Code = command.Code;
        documentType.Name = command.Name;
        documentType.IsLegallyRequired = command.IsLegallyRequired;

        documentTypes.Update(documentType);

        return documentType.Adapt<DocumentTypeResult>();
    }
}
