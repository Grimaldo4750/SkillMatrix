using SkillMatrix.Domain.Repositories;

namespace SkillMatrix.Application.Common.Responses;

/// <summary>
/// The filter, sort, and paging arguments every catalog listing accepts. Bounds are applied
/// here so that no listing can be asked for an unbounded page.
/// </summary>
public sealed record CatalogListRequest
{
    /// <summary>Largest page a caller may ask for.</summary>
    public const int MaximumPageSize = 200;

    /// <summary>Page size applied when the caller does not choose one.</summary>
    public const int DefaultPageSize = 50;

    /// <summary>Zero-based index of the page to return.</summary>
    public int PageIndex { get; init; }

    /// <summary>How many records the page should hold.</summary>
    public int PageSize { get; init; } = DefaultPageSize;

    /// <summary>Free text matched against the name and code of the record.</summary>
    public string? Search { get; init; }

    /// <summary>Restricts the result to one active state when supplied.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Restricts the result to one parent when the resource has a parent.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Which field to order by.</summary>
    public CatalogSortField SortBy { get; init; } = CatalogSortField.Name;

    /// <summary>Whether to order from highest to lowest.</summary>
    public bool SortDescending { get; init; }

    /// <summary>Converts the request into the criteria the repository accepts, applying bounds.</summary>
    /// <returns>The bounded criteria.</returns>
    public CatalogQuery ToQuery() => new(
        PageIndex < 0 ? 0 : PageIndex,
        PageSize is <= 0 or > MaximumPageSize ? DefaultPageSize : PageSize,
        string.IsNullOrWhiteSpace(Search) ? null : Search.Trim(),
        IsActive,
        ParentId,
        SortBy,
        SortDescending);
}
