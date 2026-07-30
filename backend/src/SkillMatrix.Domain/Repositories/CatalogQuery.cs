namespace SkillMatrix.Domain.Repositories;

/// <summary>
/// The uniform filter, sort, and paging criteria every catalog listing accepts. Passing this as
/// a value keeps repositories free of query composition while still serving one shared contract.
/// </summary>
/// <param name="PageIndex">Zero-based index of the page to return.</param>
/// <param name="PageSize">How many records the page holds, capped by the application layer.</param>
/// <param name="Search">Free text matched against the name and code of the record.</param>
/// <param name="IsActive">Restricts the result to one active state when supplied.</param>
/// <param name="ParentId">Restricts the result to one parent when the resource has a parent.</param>
/// <param name="SortBy">Which field to order by: name, code, or creation instant.</param>
/// <param name="SortDescending">Whether to order from highest to lowest.</param>
public sealed record CatalogQuery(
    int PageIndex,
    int PageSize,
    string? Search,
    bool? IsActive,
    Guid? ParentId,
    CatalogSortField SortBy,
    bool SortDescending);
