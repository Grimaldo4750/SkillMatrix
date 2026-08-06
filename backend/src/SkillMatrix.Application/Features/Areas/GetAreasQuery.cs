using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Lists areas, filtered, sorted, and paged.</summary>
/// <param name="PageIndex">Zero-based index of the page to return.</param>
/// <param name="PageSize">How many records the page should hold.</param>
/// <param name="Search">Free text matched against name and code.</param>
/// <param name="IsActive">Restricts the result to one active state when supplied.</param>
/// <param name="PlantId">Restricts the result to one plant when supplied.</param>
/// <param name="SortBy">One of <c>name</c>, <c>code</c>, or <c>createdOn</c>.</param>
/// <param name="SortDescending">Whether to order from highest to lowest.</param>
public sealed record GetAreasQuery(
    int PageIndex,
    int PageSize,
    string? Search,
    bool? IsActive,
    Guid? PlantId,
    string? SortBy,
    bool SortDescending) : IQuery<PagedPayload<AreaResult>>, ITenantScopedRequest;
