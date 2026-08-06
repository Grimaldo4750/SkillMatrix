using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>
/// A competency a worker can hold at an ILUO proficiency. A skill marked critical must carry at
/// least one coverage requirement, because the coverage risk calculation has no input without
/// one.
/// </summary>
public sealed class Skill : TenantEntity
{
    /// <summary>Identifier of the category the skill belongs to.</summary>
    public required Guid SkillCategoryId { get; set; }

    /// <summary>Short code that identifies the skill, unique across all skills.</summary>
    public required string Code { get; set; }

    /// <summary>Common name of the skill.</summary>
    public required string Name { get; set; }

    /// <summary>Optional explanation of what the skill covers.</summary>
    public string? Description { get; set; }

    /// <summary>Indicates that a shortage of qualified people on this skill stops the line.</summary>
    public bool IsCritical { get; set; }

    /// <summary>Indicates that the qualification lapses and has to be renewed.</summary>
    public bool Expires { get; set; }

    /// <summary>How long the qualification stays valid, in whole months, when it expires.</summary>
    public int? ValidityMonths { get; set; }

    /// <summary>Indicates that achieving the skill requires a certification document.</summary>
    public bool RequiresCertification { get; set; }

    /// <summary>The category the skill belongs to.</summary>
    public SkillCategory? SkillCategory { get; set; }

    /// <summary>Minimum staffing this skill requires, by production line and shift.</summary>
    public ICollection<SkillCoverageRequirement> CoverageRequirements { get; } = [];
}
