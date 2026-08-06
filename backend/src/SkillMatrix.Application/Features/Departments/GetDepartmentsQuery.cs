using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Lists departments, filtered, sorted, and paged.</summary>
/// <param name="PageIndex">Zero-based index of the page to return.</param>
/// <param name="PageSize">How many records the page should hold.</param>
/// <param name="Search">Free text matched against name and code.</param>
/// <param name="IsActive">Restricts the result to one active state when supplied.</param>
/// <param name="AreaId">Restricts the result to one area when supplied.</param>
/// <param name="SortBy">One of <c>name</c>, <c>code</c>, or <c>createdOn</c>.</param>
/// <param name="SortDescending">Whether to order from highest to lowest.</param>
public sealed record GetDepartmentsQuery(
    int PageIndex,
    int PageSize,
    string? Search,
    bool? IsActive,
    Guid? AreaId,
    string? SortBy,
    bool SortDescending) : IQuery<PagedPayload<DepartmentResult>>, ITenantScopedRequest;
