using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>
/// An append-only record of a competency assessment. A correction never overwrites an earlier
/// assessment: it creates a new record that names the one it supersedes and states why, so the
/// history an auditor reads is complete.
/// </summary>
public sealed class SkillEvaluation : TenantEntity
{
    /// <summary>Identifier of the assessed worker.</summary>
    public required Guid EmployeeId { get; set; }

    /// <summary>Identifier of the assessed skill.</summary>
    public required Guid SkillId { get; set; }

    /// <summary>Proficiency held before the assessment. Absent for a first assessment.</summary>
    public ProficiencyLevel? ProficiencyBefore { get; set; }

    /// <summary>Proficiency held after the assessment.</summary>
    public required ProficiencyLevel ProficiencyAfter { get; set; }

    /// <summary>Date the assessment took place.</summary>
    public required DateOnly EvaluationDate { get; set; }

    /// <summary>Identifier of the employee who performed the assessment.</summary>
    public required Guid EvaluatorEmployeeId { get; set; }

    /// <summary>How competence was assessed.</summary>
    public required EvaluationMethod Method { get; set; }

    /// <summary>Whether the worker demonstrated the assessed proficiency.</summary>
    public required EvaluationOutcome Outcome { get; set; }

    /// <summary>Observations recorded by the evaluator.</summary>
    public string? Comments { get; set; }

    /// <summary>Identifier of the supporting evidence document, where one was captured.</summary>
    public Guid? DocumentId { get; set; }

    /// <summary>Identifier of the assessment this record corrects, where it is a correction.</summary>
    public Guid? SupersedesEvaluationId { get; set; }

    /// <summary>Why the earlier assessment was corrected. Required when superseding.</summary>
    public string? CorrectionReason { get; set; }

    /// <summary>The assessed worker.</summary>
    public Employee? Employee { get; set; }

    /// <summary>The assessed skill.</summary>
    public Skill? Skill { get; set; }

    /// <summary>The employee who performed the assessment.</summary>
    public Employee? EvaluatorEmployee { get; set; }

    /// <summary>The supporting evidence document.</summary>
    public Document? Document { get; set; }
}
