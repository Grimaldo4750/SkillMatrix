using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Risk;

/// <summary>
/// One of exactly five probability levels of the risk matrix. The set is seeded and fixed in
/// size: no operation adds or removes a level, so the matrix can never be left incomplete. Only
/// the wording and the colour token are editable.
/// </summary>
public sealed class RiskProbabilityLevel : TenantEntity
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
