using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>The link between a course and a skill it grants, stating the proficiency granted.</summary>
public sealed class CourseSkill : TenantEntity
{
    /// <summary>Identifier of the granting course.</summary>
    public required Guid CourseId { get; set; }

    /// <summary>Identifier of the granted skill.</summary>
    public required Guid SkillId { get; set; }

    /// <summary>Proficiency a passing participant is granted on the skill.</summary>
    public required ProficiencyLevel GrantedProficiency { get; set; }

    /// <summary>The granting course.</summary>
    public Course? Course { get; set; }

    /// <summary>The granted skill.</summary>
    public Skill? Skill { get; set; }
}
