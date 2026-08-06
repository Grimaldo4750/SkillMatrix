using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Organization;

namespace SkillMatrix.Domain.Entities.People;

/// <summary>
/// A move from one job position level to another. The requirement evaluation that supported the
/// decision is captured as a snapshot so that an auditor can see what was true at the moment of
/// approval rather than what is true today.
/// </summary>
public sealed class Promotion : TenantEntity
{
    /// <summary>Identifier of the promoted employee.</summary>
    public required Guid EmployeeId { get; set; }

    /// <summary>Identifier of the level held before the move, absent for a first placement.</summary>
    public Guid? FromJobPositionLevelId { get; set; }

    /// <summary>Identifier of the level held after the move.</summary>
    public required Guid ToJobPositionLevelId { get; set; }

    /// <summary>Date the new level took effect.</summary>
    public required DateOnly EffectiveDate { get; set; }

    /// <summary>Why the move was approved.</summary>
    public required string Justification { get; set; }

    /// <summary>Identifier of the employee who approved the move.</summary>
    public required Guid ApprovedByEmployeeId { get; set; }

    /// <summary>
    /// The requirement profile of the target level and the proficiency held against it, captured
    /// as it stood when the move was approved.
    /// </summary>
    public required string RequirementEvaluationSnapshot { get; set; }

    /// <summary>The promoted employee.</summary>
    public Employee? Employee { get; set; }

    /// <summary>The level held before the move.</summary>
    public JobPositionLevel? FromJobPositionLevel { get; set; }

    /// <summary>The level held after the move.</summary>
    public JobPositionLevel? ToJobPositionLevel { get; set; }
}
