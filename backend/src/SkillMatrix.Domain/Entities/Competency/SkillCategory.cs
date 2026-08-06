using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>A grouping of related skills, used to organize the matrix for reading.</summary>
public sealed class SkillCategory : TenantEntity
{
    /// <summary>Short code that identifies the category, unique across all categories.</summary>
    public required string Code { get; set; }

    /// <summary>Common name of the category.</summary>
    public required string Name { get; set; }

    /// <summary>Optional explanation of what the category groups.</summary>
    public string? Description { get; set; }

    /// <summary>Skills belonging to the category.</summary>
    public ICollection<Skill> Skills { get; } = [];
}
