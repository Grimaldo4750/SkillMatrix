using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Lists the members of a mixed commission, filtered, sorted, and paged.</summary>
/// <param name="MixedCommissionId">Identifier of the commission whose members are listed.</param>
/// <param name="PageIndex">Zero-based index of the page to return.</param>
/// <param name="PageSize">How many records the page should hold.</param>
/// <param name="Search">Free text; the entity has no name or code, so this has no effect.</param>
/// <param name="IsActive">Restricts the result to one active state when supplied.</param>
/// <param name="SortBy">Accepted for shape consistency; the entity has no name or code to sort by.</param>
/// <param name="SortDescending">Whether to order from highest to lowest by creation instant.</param>
public sealed record GetMixedCommissionMembersQuery(
    Guid MixedCommissionId,
    int PageIndex,
    int PageSize,
    string? Search,
    bool? IsActive,
    string? SortBy,
    bool SortDescending) : IQuery<PagedPayload<MixedCommissionMemberResult>>, ITenantScopedRequest;
