namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>A kind of certification a worker can hold, as returned to a caller.</summary>
/// <param name="Id">Identifier of the type.</param>
/// <param name="Code">Short code, unique across all types.</param>
/// <param name="Name">Common name of the type.</param>
/// <param name="IssuerCategory">The kind of body that issues certifications of this type.</param>
/// <param name="ValidityMonths">How long a certification of this type stays valid, in whole months, where it lapses.</param>
/// <param name="RequiresDocument">Whether a certification of this type is invalid without an evidence document.</param>
/// <param name="IsActive">Whether the type is currently active.</param>
/// <param name="CreatedOn">Instant the type was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record CertificationTypeResult(
    Guid Id,
    string Code,
    string Name,
    string IssuerCategory,
    int? ValidityMonths,
    bool RequiresDocument,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
