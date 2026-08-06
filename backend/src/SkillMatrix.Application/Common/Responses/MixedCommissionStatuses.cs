using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Application.Common.Responses;

/// <summary>
/// The conversion between the caller-facing status name and the domain's
/// <see cref="MixedCommissionStatus" /> enum, kept as a plain string on the wire for the same
/// reason as <see cref="CatalogSortFields" />.
/// </summary>
public static class MixedCommissionStatuses
{
    /// <summary>Indicates whether a caller-supplied status name is one of the four known values.</summary>
    /// <param name="value">The value to check.</param>
    /// <returns><see langword="true" /> when the value is a recognized status name.</returns>
    public static bool IsKnown(string? value) => value is not null && Enum.TryParse<MixedCommissionStatus>(value, out _);

    /// <summary>Converts a validated status name into the domain enum.</summary>
    /// <param name="value">A value already confirmed by <see cref="IsKnown" />.</param>
    /// <returns>The matching domain value.</returns>
    public static MixedCommissionStatus Parse(string value) => Enum.Parse<MixedCommissionStatus>(value);
}
