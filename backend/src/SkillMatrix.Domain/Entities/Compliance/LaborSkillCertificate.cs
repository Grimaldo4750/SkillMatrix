using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Entities.People;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>
/// The constancia of labour competencies or skills issued to a worker on completing a course.
/// Every field the official format prints is captured as a snapshot taken at issuance, so that
/// later edits to the worker, the plant, the course, or the official catalogs can never change
/// what a already issued legal document says. A correction issues a new certificate that names
/// the one it supersedes.
/// </summary>
public sealed class LaborSkillCertificate : TenantEntity
{
    /// <summary>Identifier of the certified worker.</summary>
    public required Guid EmployeeId { get; set; }

    /// <summary>Full legal name of the worker as printed.</summary>
    public required string EmployeeFullNameSnapshot { get; set; }

    /// <summary>Population registry code of the worker as printed.</summary>
    public required string EmployeeCurpSnapshot { get; set; }

    /// <summary>Registered company name as printed.</summary>
    public required string PlantLegalNameSnapshot { get; set; }

    /// <summary>Taxpayer registry code of the employer as printed.</summary>
    public required string PlantRfcSnapshot { get; set; }

    /// <summary>Identifier of the session the certificate was issued from.</summary>
    public required Guid CourseSessionId { get; set; }

    /// <summary>Course name as printed.</summary>
    public required string CourseNameSnapshot { get; set; }

    /// <summary>Course length in whole hours as printed.</summary>
    public required int DurationHoursSnapshot { get; set; }

    /// <summary>First day of the execution period as printed.</summary>
    public required DateOnly PeriodFrom { get; set; }

    /// <summary>Last day of the execution period as printed.</summary>
    public required DateOnly PeriodTo { get; set; }

    /// <summary>Official thematic area code as printed.</summary>
    public required string ThematicAreaCodeSnapshot { get; set; }

    /// <summary>Official thematic area wording as printed.</summary>
    public required string ThematicAreaNameSnapshot { get; set; }

    /// <summary>Official specific occupation code as printed.</summary>
    public required string SpecificOccupationCodeSnapshot { get; set; }

    /// <summary>Official specific occupation wording as printed.</summary>
    public required string SpecificOccupationNameSnapshot { get; set; }

    /// <summary>Identifier of the training agent that delivered the course.</summary>
    public required Guid TrainingAgentId { get; set; }

    /// <summary>Name of the training agent as printed.</summary>
    public required string TrainingAgentNameSnapshot { get; set; }

    /// <summary>Labour-authority registration of the agent as printed, where it is external.</summary>
    public string? TrainingAgentRegistrationSnapshot { get; set; }

    /// <summary>Reference number printed on the certificate.</summary>
    public required string FolioNumber { get; set; }

    /// <summary>Date the certificate was issued.</summary>
    public required DateOnly IssuedOn { get; set; }

    /// <summary>Identifier of the signing instructor.</summary>
    public required Guid InstructorEmployeeId { get; set; }

    /// <summary>Identifier of the signing representative of the employer.</summary>
    public required Guid EmployerRepresentativeEmployeeId { get; set; }

    /// <summary>Identifier of the signing representative of the workers.</summary>
    public required Guid WorkerRepresentativeEmployeeId { get; set; }

    /// <summary>Identifier of the signed scan, where one was captured.</summary>
    public Guid? DocumentId { get; set; }

    /// <summary>Identifier of the certificate this one corrects, where it is a correction.</summary>
    public Guid? SupersedesCertificateId { get; set; }

    /// <summary>Why the earlier certificate was corrected. Required when superseding.</summary>
    public string? CorrectionReason { get; set; }

    /// <summary>The certified worker.</summary>
    public Employee? Employee { get; set; }

    /// <summary>The session the certificate was issued from.</summary>
    public CourseSession? CourseSession { get; set; }

    /// <summary>The training agent that delivered the course.</summary>
    public TrainingAgent? TrainingAgent { get; set; }

    /// <summary>The signed scan.</summary>
    public Document? Document { get; set; }
}
