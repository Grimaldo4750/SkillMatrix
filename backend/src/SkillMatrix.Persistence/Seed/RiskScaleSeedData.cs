namespace SkillMatrix.Persistence.Seed;

/// <summary>
/// The fixed content of the 5x5 risk matrix: five equal probability levels, five equal impact
/// levels, and the score bands that cover 1 through 25 with no gap and no overlap. Every level
/// is editable afterwards through its catalog endpoint, but none can be added or removed, so
/// these values — baked into the initial migration via <c>HasData</c> — are the matrix's only
/// source of its five rows on each scale.
///
/// The five-level naming and the five-point band width were confirmed by the maintainer on
/// 2026-07-28 as the standard shape for a 5x5 industrial risk matrix. Identifiers are fixed
/// constants, not generated at seed time: <c>HasData</c> compares seed values against the
/// previous migration's snapshot by value, so a freshly generated identifier on every design-time
/// build would look like changed data on every subsequent migration.
/// </summary>
public static class RiskScaleSeedData
{
    /// <summary>The instant recorded as <c>CreatedOn</c> for every seeded row.</summary>
    public static readonly DateTimeOffset SeededOn = new(2026, 7, 28, 0, 0, 0, TimeSpan.Zero);

    /// <summary>One seeded row of a probability or impact level.</summary>
    /// <param name="Id">Fixed identifier of the seeded row.</param>
    /// <param name="Value">Position on the scale, from one to five.</param>
    /// <param name="Name">Name shown for the level.</param>
    /// <param name="ColorToken">Design-system colour token used to render the level.</param>
    public sealed record LevelSeed(Guid Id, int Value, string Name, string ColorToken);

    /// <summary>One seeded score band of the threshold set.</summary>
    /// <param name="Id">Fixed identifier of the seeded row.</param>
    /// <param name="MinimumScore">Lowest score the band covers.</param>
    /// <param name="MaximumScore">Highest score the band covers.</param>
    /// <param name="RiskLevelName">Name of the risk level the band resolves to.</param>
    /// <param name="ColorToken">Design-system colour token used to render the band.</param>
    public sealed record ThresholdSeed(
        Guid Id,
        int MinimumScore,
        int MaximumScore,
        string RiskLevelName,
        string ColorToken);

    /// <summary>The five seeded probability levels.</summary>
    public static readonly IReadOnlyList<LevelSeed> ProbabilityLevels =
    [
        new(Guid.Parse("00000000-0000-0000-0001-000000000001"), 1, "Very Low", "success"),
        new(Guid.Parse("00000000-0000-0000-0001-000000000002"), 2, "Low", "success"),
        new(Guid.Parse("00000000-0000-0000-0001-000000000003"), 3, "Medium", "warning"),
        new(Guid.Parse("00000000-0000-0000-0001-000000000004"), 4, "High", "warning"),
        new(Guid.Parse("00000000-0000-0000-0001-000000000005"), 5, "Very High", "danger"),
    ];

    /// <summary>The five seeded impact levels.</summary>
    public static readonly IReadOnlyList<LevelSeed> ImpactLevels =
    [
        new(Guid.Parse("00000000-0000-0000-0002-000000000001"), 1, "Very Low", "success"),
        new(Guid.Parse("00000000-0000-0000-0002-000000000002"), 2, "Low", "success"),
        new(Guid.Parse("00000000-0000-0000-0002-000000000003"), 3, "Medium", "warning"),
        new(Guid.Parse("00000000-0000-0000-0002-000000000004"), 4, "High", "warning"),
        new(Guid.Parse("00000000-0000-0000-0002-000000000005"), 5, "Very High", "danger"),
    ];

    /// <summary>The five seeded score bands, covering 1 through 25 with no gap or overlap.</summary>
    public static readonly IReadOnlyList<ThresholdSeed> Thresholds =
    [
        new(Guid.Parse("00000000-0000-0000-0003-000000000001"), 1, 5, "Very Low", "success"),
        new(Guid.Parse("00000000-0000-0000-0003-000000000002"), 6, 10, "Low", "success"),
        new(Guid.Parse("00000000-0000-0000-0003-000000000003"), 11, 15, "Medium", "warning"),
        new(Guid.Parse("00000000-0000-0000-0003-000000000004"), 16, 20, "High", "warning"),
        new(Guid.Parse("00000000-0000-0000-0003-000000000005"), 21, 25, "Very High", "danger"),
    ];
}
