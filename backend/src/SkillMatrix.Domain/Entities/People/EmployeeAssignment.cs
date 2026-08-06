using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Organization;

namespace SkillMatrix.Domain.Entities.People;

/// <summary>
/// A dated placement of an employee on a job position level, production line, and shift. The
/// row is never edited: a change closes the open assignment and opens a new one, so the whole
/// placement history survives for inspection.
/// </summary>
public sealed class EmployeeAssignment : TenantEntity
{
    /// <summary>Identifier of the assigned employee.</summary>
    public required Guid EmployeeId { get; set; }

    /// <summary>Identifier of the job position level held during the period.</summary>
    public required Guid JobPositionLevelId { get; set; }

    /// <summary>Identifier of the production line worked during the period.</summary>
    public required Guid ProductionLineId { get; set; }

    /// <summary>Identifier of the shift worked during the period.</summary>
    public required Guid ShiftId { get; set; }

    /// <summary>First day the assignment was in force.</summary>
    public required DateOnly EffectiveFrom { get; set; }

    /// <summary>Last day the assignment was in force. Absent while the assignment is current.</summary>
    public DateOnly? EffectiveTo { get; set; }

    /// <summary>Why the assignment was opened or closed.</summary>
    public string? ChangeReason { get; set; }

    /// <summary>The assigned employee.</summary>
    public Employee? Employee { get; set; }

    /// <summary>The job position level held during the period.</summary>
    public JobPositionLevel? JobPositionLevel { get; set; }

    /// <summary>The production line worked during the period.</summary>
    public ProductionLine? ProductionLine { get; set; }

    /// <summary>The shift worked during the period.</summary>
    public Shift? Shift { get; set; }

    /// <summary>Indicates whether the assignment is the currently open one.</summary>
    /// <returns><see langword="true"/> when no end date has been recorded.</returns>
    public bool IsOpen() => EffectiveTo is null;
}
