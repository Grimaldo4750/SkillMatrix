using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Repositories.Evidence;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>
/// Deactivates a document type, rejecting the request when it is already inactive or when
/// active records still reference it.
/// </summary>
public sealed class DeactivateDocumentTypeHandler
    : ICommandHandler<DeactivateDocumentTypeCommand, DocumentTypeResult>
{
    private readonly IDocumentTypeRepository documentTypes;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the document type repository and the dependency guard.</summary>
    /// <param name="documentTypes">Data access for classifications of evidence documents.</param>
    /// <param name="dependencyGuard">Resolves what actively references the type.</param>
    public DeactivateDocumentTypeHandler(
        IDocumentTypeRepository documentTypes,
        IDependencyGuard dependencyGuard)
    {
        this.documentTypes = documentTypes;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<DocumentTypeResult> Handle(
        DeactivateDocumentTypeCommand command,
        CancellationToken cancellationToken)
    {
        var documentType = await documentTypes.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(DocumentType), command.Id);

        if (!documentType.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<DocumentType>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        documentTypes.SetExpectedVersion(documentType, command.RowVersion);
        documentType.Deactivate();
        documentTypes.Update(documentType);

        return documentType.Adapt<DocumentTypeResult>();
    }
}
