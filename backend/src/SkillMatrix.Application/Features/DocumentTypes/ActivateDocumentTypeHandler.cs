using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Repositories.Evidence;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Restores a deactivated document type. A type has no parent, so there is no parent-inactive rule to check.</summary>
public sealed class ActivateDocumentTypeHandler
    : ICommandHandler<ActivateDocumentTypeCommand, DocumentTypeResult>
{
    private readonly IDocumentTypeRepository documentTypes;

    /// <summary>Creates the handler over the document type repository.</summary>
    /// <param name="documentTypes">Data access for classifications of evidence documents.</param>
    public ActivateDocumentTypeHandler(IDocumentTypeRepository documentTypes) =>
        this.documentTypes = documentTypes;

    /// <inheritdoc />
    public async ValueTask<DocumentTypeResult> Handle(
        ActivateDocumentTypeCommand command,
        CancellationToken cancellationToken)
    {
        var documentType = await documentTypes.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(DocumentType), command.Id);

        if (documentType.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        documentTypes.SetExpectedVersion(documentType, command.RowVersion);
        documentType.Activate();
        documentTypes.Update(documentType);

        return documentType.Adapt<DocumentTypeResult>();
    }
}
