using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Evidence;

/// <summary>
/// Metadata for a file held as evidence. The content hash is what lets an auditor assert that
/// the stored file is the file that was captured. A document is never replaced in place: a
/// correction attaches a new one that names the document it supersedes. Who uploaded it and
/// when is answered by the audit trail, not by columns here.
/// </summary>
public sealed class Document : TenantEntity
{
    /// <summary>Identifier of the classification the document falls under.</summary>
    public required Guid DocumentTypeId { get; set; }

    /// <summary>File name as captured.</summary>
    public required string OriginalFileName { get; set; }

    /// <summary>Media type of the content.</summary>
    public required string ContentType { get; set; }

    /// <summary>Size of the content in bytes.</summary>
    public required long SizeBytes { get; set; }

    /// <summary>Hash of the content, used for integrity and to reject a duplicate capture.</summary>
    public required string Sha256Hash { get; set; }

    /// <summary>Opaque key the storage abstraction uses to retrieve the content.</summary>
    public required string StorageKey { get; set; }

    /// <summary>Name of the entity type the document evidences.</summary>
    public required string OwnerEntityType { get; set; }

    /// <summary>Identifier of the record the document evidences.</summary>
    public required Guid OwnerEntityId { get; set; }

    /// <summary>Identifier of the document this one replaces, where it is a correction.</summary>
    public Guid? SupersedesDocumentId { get; set; }

    /// <summary>The classification the document falls under.</summary>
    public DocumentType? DocumentType { get; set; }
}
