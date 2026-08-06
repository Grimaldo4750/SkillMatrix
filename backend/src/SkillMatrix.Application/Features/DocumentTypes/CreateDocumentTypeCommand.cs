using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Creates a classification of evidence document.</summary>
/// <param name="Code">Short code, unique across all types.</param>
/// <param name="Name">Common name of the type.</param>
/// <param name="IsLegallyRequired">Whether a document of this type is required by law or an official standard.</param>
public sealed record CreateDocumentTypeCommand(string Code, string Name, bool IsLegallyRequired)
    : ICommand<DocumentTypeResult>, ITenantScopedRequest;
