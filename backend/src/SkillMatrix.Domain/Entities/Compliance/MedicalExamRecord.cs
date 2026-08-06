using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Entities.People;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>
/// A medical examination performed on a worker in connection with psychosocial risk, which the
/// official standard requires the work centre to keep a record of. Confidential to the subject.
/// </summary>
public sealed class MedicalExamRecord : TenantEntity
{
    /// <summary>Identifier of the examined worker.</summary>
    public required Guid EmployeeId { get; set; }

    /// <summary>What kind of examination was performed.</summary>
    public required string ExamType { get; set; }

    /// <summary>Date the examination was performed.</summary>
    public required DateOnly PerformedOn { get; set; }

    /// <summary>Summary of the finding, kept to what the record must evidence.</summary>
    public string? ResultSummary { get; set; }

    /// <summary>Identifier of the supporting document, where one was captured.</summary>
    public Guid? DocumentId { get; set; }

    /// <summary>The examined worker.</summary>
    public Employee? Employee { get; set; }

    /// <summary>The supporting document.</summary>
    public Document? Document { get; set; }
}
