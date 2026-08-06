using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Reads one document type by identifier.</summary>
/// <param name="Id">Identifier of the type.</param>
public sealed record GetDocumentTypeByIdQuery(Guid Id) : IQuery<DocumentTypeResult>, ITenantScopedRequest;
