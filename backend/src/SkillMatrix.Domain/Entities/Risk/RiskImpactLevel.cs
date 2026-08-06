using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Risk;

/// <summary>
/// One of exactly five impact levels of the risk matrix, following the same fixed-size rule as
/// the probability scale.
/// </summary>
public sealed class RiskImpactLevel : TenantEntity
{
    /// <summary>Position on the scale, from one to five. Immutable once seeded.</summary>
    public required int Value { get; set; }

    /// <summary>Name shown for the level.</summary>
    public required string Name { get; set; }

    /// <summary>Explanation of when the level applies.</summary>
    public string? Description { get; set; }

    /// <summary>Design-system colour token used to render the level.</summary>
    public required string ColorToken { get; set; }
}
