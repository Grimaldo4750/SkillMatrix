using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>Lists mixed commissions, optionally restricted to one plant, sorted, and paged.</summary>
/// <param name="PageIndex">Zero-based index of the page to return.</param>
/// <param name="PageSize">How many records the page should hold.</param>
/// <param name="Search">Free text; the entity has no name or code, so this has no effect.</param>
/// <param name="IsActive">Restricts the result to one active state when supplied.</param>
/// <param name="PlantId">Restricts the result to one plant when supplied.</param>
/// <param name="SortBy">Accepted for shape consistency; the catalog always sorts by establishment date.</param>
/// <param name="SortDescending">Whether to order from highest to lowest.</param>
public sealed record GetMixedCommissionsQuery(
    int PageIndex,
    int PageSize,
    string? Search,
    bool? IsActive,
    Guid? PlantId,
    string? SortBy,
    bool SortDescending) : IQuery<PagedPayload<MixedCommissionResult>>, ITenantScopedRequest;
