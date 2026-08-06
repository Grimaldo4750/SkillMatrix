using SkillMatrix.Domain.Repositories;

namespace SkillMatrix.Application.Common.Responses;

/// <summary>
/// The caller-facing sort field names every catalog listing accepts, and the conversion between
/// them and the domain's <see cref="CatalogSortField" /> enum. Kept as plain strings on the
/// wire so an unrecognized value is an ordinary field-level validation failure rather than a
/// model-binding error that bypasses the response envelope.
/// </summary>
public static class CatalogSortFields
{
    /// <summary>Sort by the common name of the record.</summary>
    public const string Name = "name";

    /// <summary>Sort by the short code of the record.</summary>
    public const string Code = "code";

    /// <summary>Sort by the instant the record was created.</summary>
    public const string CreatedOn = "createdOn";

    /// <summary>Indicates whether a caller-supplied sort field name is recognized.</summary>
    /// <param name="value">The value to check, or <see langword="null" /> for the default.</param>
    /// <returns><see langword="true" /> when the value is absent or one of the known names.</returns>
    public static bool IsKnown(string? value) =>
        value is null or Name or Code or CreatedOn;

    /// <summary>Converts a validated sort field name into the domain enum.</summary>
    /// <param name="value">A value already confirmed by <see cref="IsKnown" />.</param>
    /// <returns>The matching domain value, defaulting to <see cref="CatalogSortField.Name" />.</returns>
    public static CatalogSortField Parse(string? value) => value switch
    {
        Code => CatalogSortField.Code,
        CreatedOn => CatalogSortField.CreatedOn,
        _ => CatalogSortField.Name,
    };
}
