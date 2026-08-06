using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Evidence;

/// <summary>A classification of evidence documents, marking which kinds the law requires.</summary>
public sealed class DocumentType : TenantEntity
{
    /// <summary>Short code that identifies the type, unique across all types.</summary>
    public required string Code { get; set; }

    /// <summary>Common name of the type.</summary>
    public required string Name { get; set; }

    /// <summary>Indicates that a record of this kind is invalid without the document.</summary>
    public bool IsLegallyRequired { get; set; }
}
