using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>
/// One cell of the skills matrix: what a named worker can do, at what proficiency, and until
/// when. The expiry date is fixed when the proficiency is achieved and never recalculated, so
/// that shortening the validity of a skill cannot rewrite a competency record after the fact.
/// </summary>
public sealed class EmployeeSkill : TenantEntity
{
    /// <summary>Identifier of the worker holding the skill.</summary>
    public required Guid EmployeeId { get; set; }

    /// <summary>Identifier of the skill held.</summary>
    public required Guid SkillId { get; set; }

    /// <summary>Proficiency currently held.</summary>
    public required ProficiencyLevel CurrentProficiency { get; set; }

    /// <summary>Date the current proficiency was achieved.</summary>
    public required DateOnly AchievedOn { get; set; }

    /// <summary>Date the qualification lapses, fixed at the moment it was achieved.</summary>
    public DateOnly? ExpiresOn { get; set; }

    /// <summary>Identifier of the employee who performed the most recent evaluation.</summary>
    public Guid? LastEvaluatedByEmployeeId { get; set; }

    /// <summary>Lifecycle state of the qualification.</summary>
    public EmployeeSkillStatus Status { get; set; } = EmployeeSkillStatus.Valid;

    /// <summary>The worker holding the skill.</summary>
    public Employee? Employee { get; set; }

    /// <summary>The skill held.</summary>
    public Skill? Skill { get; set; }

    /// <summary>The employee who performed the most recent evaluation.</summary>
    public Employee? LastEvaluatedByEmployee { get; set; }
}
