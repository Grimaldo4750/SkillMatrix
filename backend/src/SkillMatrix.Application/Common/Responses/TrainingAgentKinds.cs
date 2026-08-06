using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Application.Common.Responses;

/// <summary>
/// The conversion between the caller-facing kind name and the domain's
/// <see cref="TrainingAgentKind" /> enum, kept as a plain string on the wire for the same reason
/// as <see cref="CatalogSortFields" />.
/// </summary>
public static class TrainingAgentKinds
{
    /// <summary>Indicates whether a caller-supplied kind name is one of the two known values.</summary>
    /// <param name="value">The value to check.</param>
    /// <returns><see langword="true" /> when the value is a recognized kind name.</returns>
    public static bool IsKnown(string? value) => value is not null && Enum.TryParse<TrainingAgentKind>(value, out _);

    /// <summary>Converts a validated kind name into the domain enum.</summary>
    /// <param name="value">A value already confirmed by <see cref="IsKnown" />.</param>
    /// <returns>The matching domain value.</returns>
    public static TrainingAgentKind Parse(string value) => Enum.Parse<TrainingAgentKind>(value);
}
