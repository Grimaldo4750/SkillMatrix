using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Lists the requirement profile of a job position level, filtered, sorted, and paged.</summary>
/// <param name="JobPositionLevelId">Identifier of the level whose requirements are listed.</param>
/// <param name="PageIndex">Zero-based index of the page to return.</param>
/// <param name="PageSize">How many records the page should hold.</param>
/// <param name="Search">Free text; the entity has no name or code, so this has no effect.</param>
/// <param name="IsActive">Restricts the result to one active state when supplied.</param>
/// <param name="SortBy">Accepted for shape consistency; the entity has no name or code to sort by.</param>
/// <param name="SortDescending">Whether to order from highest to lowest by creation instant.</param>
public sealed record GetJobPositionRequirementsQuery(
    Guid JobPositionLevelId,
    int PageIndex,
    int PageSize,
    string? Search,
    bool? IsActive,
    string? SortBy,
    bool SortDescending) : IQuery<PagedPayload<JobPositionRequirementResult>>, ITenantScopedRequest;
