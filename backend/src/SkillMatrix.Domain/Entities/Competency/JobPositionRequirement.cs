using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>
/// A skill a job position level requires, at a stated minimum proficiency. Together these form
/// the requirement profile that defines a competency gap and that a promotion is evaluated
/// against.
/// </summary>
public sealed class JobPositionRequirement : TenantEntity
{
    /// <summary>Identifier of the job position level the requirement belongs to.</summary>
    public required Guid JobPositionLevelId { get; set; }

    /// <summary>Identifier of the required skill.</summary>
    public required Guid SkillId { get; set; }

    /// <summary>Lowest proficiency that satisfies the requirement.</summary>
    public required ProficiencyLevel MinimumProficiency { get; set; }

    /// <summary>Indicates that the requirement must be met rather than merely preferred.</summary>
    public bool IsMandatory { get; set; } = true;

    /// <summary>The job position level the requirement belongs to.</summary>
    public JobPositionLevel? JobPositionLevel { get; set; }

    /// <summary>The required skill.</summary>
    public Skill? Skill { get; set; }
}
