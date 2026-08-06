using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Organization;

/// <summary>
/// An internal grade of a job position. It carries the skill requirement profile and is the
/// target a promotion is evaluated against: the next level is the one with the next-highest
/// ordinal in the same job position.
/// </summary>
public sealed class JobPositionLevel : TenantEntity
{
    /// <summary>Identifier of the job position the level belongs to.</summary>
    public required Guid JobPositionId { get; set; }

    /// <summary>Short code that identifies the level, unique within its job position.</summary>
    public required string Code { get; set; }

    /// <summary>Common name of the level.</summary>
    public required string Name { get; set; }

    /// <summary>Progression order within the job position. Unique within it and greater than zero.</summary>
    public required int Ordinal { get; set; }

    /// <summary>The job position the level belongs to.</summary>
    public JobPosition? JobPosition { get; set; }
}
