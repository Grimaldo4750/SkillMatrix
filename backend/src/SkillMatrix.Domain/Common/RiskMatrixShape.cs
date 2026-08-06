namespace SkillMatrix.Domain.Common;

/// <summary>
/// The standard shape of a risk matrix: five probability levels, five impact levels, and the
/// score bands covering every product of the two.
///
/// It lives in the domain rather than in the persistence layer because it is a rule about what a
/// matrix is, not a detail of how one is stored. The five-level naming and the five-point band
/// width were confirmed by the maintainer on 2026-07-28 as the standard shape for a five-by-five
/// industrial risk matrix.
/// </summary>
public static class RiskMatrixShape
{
    /// <summary>One level of the probability or impact scale.</summary>
    /// <param name="Value">Position on the scale, from one to five.</param>
    /// <param name="Name">Name shown for the level.</param>
    /// <param name="ColorToken">Design-system colour token used to render the level.</param>
    public sealed record Level(int Value, string Name, string ColorToken);

    /// <summary>One score band of the threshold set.</summary>
    /// <param name="MinimumScore">Lowest score the band covers.</param>
    /// <param name="MaximumScore">Highest score the band covers.</param>
    /// <param name="RiskLevelName">Name of the risk level the band resolves to.</param>
    /// <param name="ColorToken">Design-system colour token used to render the band.</param>
    public sealed record Band(int MinimumScore, int MaximumScore, string RiskLevelName, string ColorToken);

    /// <summary>The five levels every scale is created with, in ascending order.</summary>
    public static readonly IReadOnlyList<Level> Levels =
    [
        new(1, "Very Low", "success"),
        new(2, "Low", "success"),
        new(3, "Medium", "warning"),
        new(4, "High", "warning"),
        new(5, "Very High", "danger"),
    ];

    /// <summary>The five score bands, covering one through twenty-five with no gap or overlap.</summary>
    public static readonly IReadOnlyList<Band> Bands =
    [
        new(1, 5, "Very Low", "success"),
        new(6, 10, "Low", "success"),
        new(11, 15, "Medium", "warning"),
        new(16, 20, "High", "warning"),
        new(21, 25, "Very High", "danger"),
    ];
}
