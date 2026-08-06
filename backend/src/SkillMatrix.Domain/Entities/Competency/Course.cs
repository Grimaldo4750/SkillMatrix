using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>
/// A training offering. Duration in hours, thematic area, and specific occupation are mandatory
/// because the labour skill certificate issued from a session of this course requires all three.
/// </summary>
public sealed class Course : TenantEntity
{
    /// <summary>Short code that identifies the course, unique across all courses.</summary>
    public required string Code { get; set; }

    /// <summary>Common name of the course, reproduced on the certificate.</summary>
    public required string Name { get; set; }

    /// <summary>Optional explanation of what the course covers.</summary>
    public string? Description { get; set; }

    /// <summary>Length of the course in whole hours, reproduced on the certificate.</summary>
    public required int DurationHours { get; set; }

    /// <summary>How the course is delivered.</summary>
    public required CourseModality Modality { get; set; }

    /// <summary>Identifier of the official thematic area the course falls under.</summary>
    public required Guid ThematicAreaId { get; set; }

    /// <summary>Identifier of the official specific occupation the course targets.</summary>
    public required Guid SpecificOccupationId { get; set; }

    /// <summary>Indicates that law or an official standard requires this course.</summary>
    public bool IsLegallyMandatory { get; set; }

    /// <summary>How long the resulting qualification stays valid, in whole months, where it lapses.</summary>
    public int? ValidityMonths { get; set; }

    /// <summary>The official thematic area the course falls under.</summary>
    public ThematicArea? ThematicArea { get; set; }

    /// <summary>The official specific occupation the course targets.</summary>
    public SpecificOccupation? SpecificOccupation { get; set; }

    /// <summary>Skills the course grants, with the proficiency each is granted at.</summary>
    public ICollection<CourseSkill> GrantedSkills { get; } = [];
}
