using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>A kind of certification a worker can hold, and the rules its records follow.</summary>
public sealed class CertificationType : TenantEntity
{
    /// <summary>Short code that identifies the type, unique across all types.</summary>
    public required string Code { get; set; }

    /// <summary>Common name of the type.</summary>
    public required string Name { get; set; }

    /// <summary>The kind of body that issues certifications of this type.</summary>
    public required IssuerCategory IssuerCategory { get; set; }

    /// <summary>How long a certification of this type stays valid, in whole months, where it lapses.</summary>
    public int? ValidityMonths { get; set; }

    /// <summary>Indicates that a certification of this type is invalid without an evidence document.</summary>
    public bool RequiresDocument { get; set; }
}
