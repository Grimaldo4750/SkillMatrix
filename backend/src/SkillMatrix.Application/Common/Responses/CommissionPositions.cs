using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Application.Common.Responses;

/// <summary>
/// The conversion between the caller-facing office name and the domain's
/// <see cref="CommissionPosition" /> enum, kept as a plain string on the wire for the same
/// reason as <see cref="CatalogSortFields" />.
/// </summary>
public static class CommissionPositions
{
    /// <summary>Indicates whether a caller-supplied office name is one of the three known values.</summary>
    /// <param name="value">The value to check.</param>
    /// <returns><see langword="true" /> when the value is a recognized office name.</returns>
    public static bool IsKnown(string? value) => value is not null && Enum.TryParse<CommissionPosition>(value, out _);

    /// <summary>Converts a validated office name into the domain enum.</summary>
    /// <param name="value">A value already confirmed by <see cref="IsKnown" />.</param>
    /// <returns>The matching domain value.</returns>
    public static CommissionPosition Parse(string value) => Enum.Parse<CommissionPosition>(value);
}
