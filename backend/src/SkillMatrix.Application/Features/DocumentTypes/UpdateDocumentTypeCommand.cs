using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Replaces the writable fields of a document type.</summary>
/// <param name="Id">Identifier of the type.</param>
/// <param name="Code">Short code, unique across all types.</param>
/// <param name="Name">Common name of the type.</param>
/// <param name="IsLegallyRequired">Whether a document of this type is required by law or an official standard.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateDocumentTypeCommand(
    Guid Id,
    string Code,
    string Name,
    bool IsLegallyRequired,
    byte[] RowVersion) : ICommand<DocumentTypeResult>, ITenantScopedRequest;
