using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Application.Common.Responses;

/// <summary>
/// The conversion between the caller-facing modality name and the domain's
/// <see cref="CourseModality" /> enum, kept as a plain string on the wire for the same reason as
/// <see cref="CatalogSortFields" /> and <see cref="ProficiencyLevels" />.
/// </summary>
public static class CourseModalities
{
    /// <summary>Indicates whether a caller-supplied modality name is one of the four known values.</summary>
    /// <param name="value">The value to check.</param>
    /// <returns><see langword="true" /> when the value is a recognized modality name.</returns>
    public static bool IsKnown(string? value) => value is not null && Enum.TryParse<CourseModality>(value, out _);

    /// <summary>Converts a validated modality name into the domain enum.</summary>
    /// <param name="value">A value already confirmed by <see cref="IsKnown" />.</param>
    /// <returns>The matching domain value.</returns>
    public static CourseModality Parse(string value) => Enum.Parse<CourseModality>(value);
}
