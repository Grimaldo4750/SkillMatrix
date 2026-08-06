namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>A classification of an evidence document, as returned to a caller.</summary>
/// <param name="Id">Identifier of the document type.</param>
/// <param name="Code">Short code, unique across all types.</param>
/// <param name="Name">Common name of the type.</param>
/// <param name="IsLegallyRequired">Whether a document of this type is required by law or an official standard.</param>
/// <param name="IsActive">Whether the type is currently active.</param>
/// <param name="CreatedOn">Instant the type was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record DocumentTypeResult(
    Guid Id,
    string Code,
    string Name,
    bool IsLegallyRequired,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
