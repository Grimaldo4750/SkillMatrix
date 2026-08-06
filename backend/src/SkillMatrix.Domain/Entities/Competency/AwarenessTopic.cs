using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Organization;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>
/// A subject every worker, or every worker in named job positions, must be made aware of. The
/// automotive quality standard treats awareness as distinct from competence, so acknowledgement
/// is recorded separately from evaluation.
/// </summary>
public sealed class AwarenessTopic : TenantEntity
{
    /// <summary>Short code that identifies the topic, unique across all topics.</summary>
    public required string Code { get; set; }

    /// <summary>Common name of the topic.</summary>
    public required string Name { get; set; }

    /// <summary>Explanation of what workers must be made aware of.</summary>
    public string? Description { get; set; }

    /// <summary>Indicates that the topic reaches the whole workforce rather than named positions.</summary>
    public bool AppliesToAllEmployees { get; set; } = true;

    /// <summary>Job positions the topic applies to, when it does not reach the whole workforce.</summary>
    public ICollection<JobPosition> JobPositions { get; } = [];
}
