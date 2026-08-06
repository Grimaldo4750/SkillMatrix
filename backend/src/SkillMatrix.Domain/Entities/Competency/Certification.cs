using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>
/// A certification held by a worker. Renewal creates a new record that supersedes the previous
/// one rather than extending it, so the full chain of issue and expiry dates stays readable.
/// </summary>
public sealed class Certification : TenantEntity
{
    /// <summary>Identifier of the certified worker.</summary>
    public required Guid EmployeeId { get; set; }

    /// <summary>Identifier of the kind of certification held.</summary>
    public required Guid CertificationTypeId { get; set; }

    /// <summary>Reference number printed on the certificate.</summary>
    public required string FolioNumber { get; set; }

    /// <summary>Date the certificate was issued.</summary>
    public required DateOnly IssuedOn { get; set; }

    /// <summary>Date the certificate lapses, where it does.</summary>
    public DateOnly? ExpiresOn { get; set; }

    /// <summary>Identifier of the issuing training agent, where the issuer is a registered agent.</summary>
    public Guid? IssuingTrainingAgentId { get; set; }

    /// <summary>Name of the issuing body, where it is not a registered agent.</summary>
    public string? IssuingBodyName { get; set; }

    /// <summary>Lifecycle state of the certification.</summary>
    public CertificationStatus Status { get; set; } = CertificationStatus.Valid;

    /// <summary>Identifier of the scanned certificate, where the type requires one.</summary>
    public Guid? DocumentId { get; set; }

    /// <summary>Identifier of the certification this record replaces on renewal or correction.</summary>
    public Guid? SupersedesCertificationId { get; set; }

    /// <summary>The certified worker.</summary>
    public Employee? Employee { get; set; }

    /// <summary>The kind of certification held.</summary>
    public CertificationType? CertificationType { get; set; }

    /// <summary>The issuing training agent.</summary>
    public TrainingAgent? IssuingTrainingAgent { get; set; }

    /// <summary>The scanned certificate.</summary>
    public Document? Document { get; set; }
}
