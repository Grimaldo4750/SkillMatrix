using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Application.Common.Responses;

/// <summary>
/// The conversion between the caller-facing issuer category name and the domain's
/// <see cref="IssuerCategory" /> enum, kept as a plain string on the wire for the same reason as
/// <see cref="CatalogSortFields" />.
/// </summary>
public static class IssuerCategories
{
    /// <summary>Indicates whether a caller-supplied issuer category name is one of the three known values.</summary>
    /// <param name="value">The value to check.</param>
    /// <returns><see langword="true" /> when the value is a recognized issuer category name.</returns>
    public static bool IsKnown(string? value) => value is not null && Enum.TryParse<IssuerCategory>(value, out _);

    /// <summary>Converts a validated issuer category name into the domain enum.</summary>
    /// <param name="value">A value already confirmed by <see cref="IsKnown" />.</param>
    /// <returns>The matching domain value.</returns>
    public static IssuerCategory Parse(string value) => Enum.Parse<IssuerCategory>(value);
}
