using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Application.Common.Responses;

/// <summary>
/// The conversion between the caller-facing side name and the domain's
/// <see cref="RepresentedSide" /> enum, kept as a plain string on the wire for the same reason
/// as <see cref="CatalogSortFields" />.
/// </summary>
public static class RepresentedSides
{
    /// <summary>Indicates whether a caller-supplied side name is one of the two known values.</summary>
    /// <param name="value">The value to check.</param>
    /// <returns><see langword="true" /> when the value is a recognized side name.</returns>
    public static bool IsKnown(string? value) => value is not null && Enum.TryParse<RepresentedSide>(value, out _);

    /// <summary>Converts a validated side name into the domain enum.</summary>
    /// <param name="value">A value already confirmed by <see cref="IsKnown" />.</param>
    /// <returns>The matching domain value.</returns>
    public static RepresentedSide Parse(string value) => Enum.Parse<RepresentedSide>(value);
}
