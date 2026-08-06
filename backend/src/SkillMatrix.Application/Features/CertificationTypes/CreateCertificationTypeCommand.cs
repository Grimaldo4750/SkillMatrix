using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Creates a kind of certification.</summary>
/// <param name="Code">Short code, unique across all types.</param>
/// <param name="Name">Common name of the type.</param>
/// <param name="IssuerCategory">The kind of body that issues certifications of this type.</param>
/// <param name="ValidityMonths">How long a certification of this type stays valid, in whole months, where it lapses.</param>
/// <param name="RequiresDocument">Whether a certification of this type is invalid without an evidence document.</param>
public sealed record CreateCertificationTypeCommand(
    string Code,
    string Name,
    string IssuerCategory,
    int? ValidityMonths,
    bool RequiresDocument) : ICommand<CertificationTypeResult>, ITenantScopedRequest;
