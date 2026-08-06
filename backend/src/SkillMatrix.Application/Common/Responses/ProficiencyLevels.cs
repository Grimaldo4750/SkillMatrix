using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Application.Common.Responses;

/// <summary>
/// The conversion between the caller-facing ILUO proficiency name and the domain's
/// <see cref="ProficiencyLevel" /> enum. Kept as a plain string on the wire so an unrecognized
/// value is an ordinary field-level validation failure rather than a model-binding error that
/// bypasses the response envelope — the same reasoning as <see cref="CatalogSortFields" />.
/// </summary>
public static class ProficiencyLevels
{
    /// <summary>Indicates whether a caller-supplied proficiency name is one of the four ILUO levels.</summary>
    /// <param name="value">The value to check.</param>
    /// <returns><see langword="true" /> when the value is a recognized proficiency name.</returns>
    public static bool IsKnown(string? value) => value is not null && Enum.TryParse<ProficiencyLevel>(value, out _);

    /// <summary>Converts a validated proficiency name into the domain enum.</summary>
    /// <param name="value">A value already confirmed by <see cref="IsKnown" />.</param>
    /// <returns>The matching domain value.</returns>
    public static ProficiencyLevel Parse(string value) => Enum.Parse<ProficiencyLevel>(value);
}
