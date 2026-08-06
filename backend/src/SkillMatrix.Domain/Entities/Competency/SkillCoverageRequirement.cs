using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>
/// The minimum number of workers that must hold a skill at a given proficiency on a given
/// production line and shift. The gap between this minimum and the qualified headcount is the
/// coverage risk of a critical skill.
/// </summary>
public sealed class SkillCoverageRequirement : TenantEntity
{
    /// <summary>Identifier of the skill the requirement constrains.</summary>
    public required Guid SkillId { get; set; }

    /// <summary>Identifier of the production line the requirement applies to.</summary>
    public required Guid ProductionLineId { get; set; }

    /// <summary>Identifier of the shift the requirement applies to.</summary>
    public required Guid ShiftId { get; set; }

    /// <summary>Lowest proficiency that counts towards the requirement.</summary>
    public required ProficiencyLevel MinimumProficiency { get; set; }

    /// <summary>How many workers must reach the minimum proficiency.</summary>
    public required int MinimumQualifiedHeadcount { get; set; }

    /// <summary>The skill the requirement constrains.</summary>
    public Skill? Skill { get; set; }

    /// <summary>The production line the requirement applies to.</summary>
    public ProductionLine? ProductionLine { get; set; }

    /// <summary>The shift the requirement applies to.</summary>
    public Shift? Shift { get; set; }
}
